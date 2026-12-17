using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Context.Propagation;

namespace BuildingBlocks.Infrastructure.EventBusRabbitmq;

public sealed class RabbitMQEventBus : IEventBus, IDisposable, IHostedService
{
    private const string ExchangeName = "eshop_event_bus";

    private readonly ILogger<RabbitMQEventBus> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly int _retryCount;
    private readonly TextMapPropagator _propagator;
    private readonly ActivitySource _activitySource;
    private readonly string _queueName;
    private readonly EventBusSubscriptionInfo _subscriptionInfo;
    private IConnection? _rabbitMQConnection;
    private IModel? _consumerChannel;

    public RabbitMQEventBus(
        ILogger<RabbitMQEventBus> logger,
        IServiceProvider serviceProvider,
        IOptions<EventBusOptions> options,
        IOptions<EventBusSubscriptionInfo> subscriptionOptions,
        RabbitMQTelemetry rabbitMQTelemetry)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
        _retryCount = options.Value.RetryCount;
        _propagator = rabbitMQTelemetry.Propagator;
        _activitySource = rabbitMQTelemetry.ActivitySource;
        _queueName = options.Value.SubscriptionClientName;
        _subscriptionInfo = subscriptionOptions.Value;
    }

    public async Task PublishAsync(IntegrationEvent @event)
    {
        ArgumentNullException.ThrowIfNull(@event);

        var policy = Policy.Handle<BrokerUnreachableException>()
            .Or<SocketException>()
            .WaitAndRetryAsync(
                _retryCount,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

        var routingKey = @event.GetType().Name;
        var body = SerializeMessage(@event);
        var activityName = $"{routingKey} publish";

        await policy.ExecuteAsync(() =>
        {
            using var channel = _rabbitMQConnection?.CreateModel()
                ?? throw new InvalidOperationException("RabbitMQ connection is not open.");
            channel.ExchangeDeclare(exchange: ExchangeName, type: "direct");
            channel.ConfirmSelect();
            var returned = 0;
            channel.BasicReturn += (_, _) => Interlocked.Exchange(ref returned, 1);
            using var activity = _activitySource.StartActivity(activityName, ActivityKind.Producer);
            var contextToInject = activity?.Context ?? Activity.Current?.Context ?? default;
            var properties = channel.CreateBasicProperties();
            properties.DeliveryMode = 2;
            properties.Headers ??= new Dictionary<string, object>();

            _propagator.Inject(
                new PropagationContext(contextToInject, Baggage.Current),
                properties,
                static (props, key, value) => props.Headers[key] = value);

            SetActivityContext(activity, routingKey, "publish");
            channel.BasicPublish(
                exchange: ExchangeName,
                routingKey: routingKey,
                mandatory: @event is IRequiresSubscriber,
                basicProperties: properties,
                body: body);
            channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(10));
            if (Volatile.Read(ref returned) != 0)
                throw new InvalidOperationException($"No queue is bound for event '{routingKey}'.");

            return Task.CompletedTask;
        });
    }

    private static void SetActivityContext(Activity? activity, string routingKey, string operation)
    {
        activity?.SetTag("messaging.system", "rabbitmq");
        activity?.SetTag("messaging.destination_kind", "queue");
        activity?.SetTag("messaging.operation", operation);
        activity?.SetTag("messaging.destination.name", routingKey);
        activity?.SetTag("messaging.rabbitmq.routing_key", routingKey);
    }

    private static void SetExceptionTags(Activity? activity, Exception exception)
    {
        activity?.SetTag("exception.type", exception.GetType().FullName);
        activity?.SetStatus(ActivityStatusCode.Error);
    }

    public void Dispose()
    {
        _consumerChannel?.Dispose();
    }

    private async Task OnMessageReceived(object sender, BasicDeliverEventArgs eventArgs)
    {
        static IEnumerable<string> ExtractTraceContext(IBasicProperties properties, string key)
        {
            if (properties.Headers is not null &&
                properties.Headers.TryGetValue(key, out var value) &&
                value is byte[] bytes)
            {
                return new[] { Encoding.UTF8.GetString(bytes) };
            }

            return Array.Empty<string>();
        }

        var parentContext = _propagator.Extract(
            default,
            eventArgs.BasicProperties,
            ExtractTraceContext);
        Baggage.Current = parentContext.Baggage;

        var activityName = $"{eventArgs.RoutingKey} receive";
        using var activity = _activitySource.StartActivity(
            activityName,
            ActivityKind.Consumer,
            parentContext.ActivityContext);
        SetActivityContext(activity, eventArgs.RoutingKey, "receive");

        var message = Encoding.UTF8.GetString(eventArgs.Body.Span);
        try
        {
            await ProcessEvent(eventArgs.RoutingKey, message);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Error processing RabbitMQ message.");
            SetExceptionTags(activity, exception);
            _consumerChannel?.BasicNack(eventArgs.DeliveryTag, multiple: false, requeue: true);
            return;
        }

        _consumerChannel?.BasicAck(eventArgs.DeliveryTag, multiple: false);
    }

    private async Task ProcessEvent(string eventName, string message)
    {
        await using var scope = _serviceProvider.CreateAsyncScope();

        if (!_subscriptionInfo.EventTypes.TryGetValue(eventName, out var eventType))
        {
            _logger.LogWarning("Unable to resolve event type for event name {EventName}", eventName);
            return;
        }

        if (!_subscriptionInfo.HandlerTypes.TryGetValue(eventType, out var handlerTypes))
        {
            return;
        }

        var integrationEvent = DeserializeMessage(message, eventType);
        foreach (var handlerType in handlerTypes)
        {
            var handler = (IIntegrationEventHandler)scope.ServiceProvider.GetRequiredService(handlerType);
            await handler.Handle(integrationEvent);
        }
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026")]
    [UnconditionalSuppressMessage("AOT", "IL3050")]
    private IntegrationEvent DeserializeMessage(string message, Type eventType)
    {
        return JsonSerializer.Deserialize(message, eventType, _subscriptionInfo.JsonSerializerOptions)
            as IntegrationEvent
            ?? throw new JsonException($"Unable to deserialize integration event '{eventType.Name}'.");
    }

    [UnconditionalSuppressMessage("Trimming", "IL2026")]
    [UnconditionalSuppressMessage("AOT", "IL3050")]
    private byte[] SerializeMessage(IntegrationEvent @event)
    {
        return JsonSerializer.SerializeToUtf8Bytes(
            @event,
            @event.GetType(),
            _subscriptionInfo.JsonSerializerOptions);
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _logger.LogInformation("Starting RabbitMQ connection");
        _rabbitMQConnection = _serviceProvider.GetRequiredService<IConnection>();
        if (!_rabbitMQConnection.IsOpen)
        {
            throw new InvalidOperationException("RabbitMQ connection is not open.");
        }

        _consumerChannel = _rabbitMQConnection.CreateModel();
        _consumerChannel.CallbackException += (_, args) =>
            _logger.LogWarning(args.Exception, "Error with RabbitMQ consumer channel");
        _consumerChannel.ExchangeDeclare(exchange: ExchangeName, type: "direct");
        _consumerChannel.QueueDeclare(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        foreach (var eventName in _subscriptionInfo.EventTypes.Keys)
        {
            _consumerChannel.QueueBind(
                queue: _queueName,
                exchange: ExchangeName,
                routingKey: eventName);
        }

        var consumer = new AsyncEventingBasicConsumer(_consumerChannel);
        consumer.Received += OnMessageReceived;
        _consumerChannel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _consumerChannel?.Close();
        return Task.CompletedTask;
    }
}
