using BuildingBlocks.Infrastructure.EventBusRabbitmq;
using BuildingBlocks.Application.EventBus;
using BuildingBlocks.Application.EventBus.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry.Trace;

namespace Microsoft.Extensions.DependencyInjection;

public static class RabbitMqDependencyInjectionExtensions
{
    private const string SectionName = "EventBus";

    public static IEventBusBuilder AddRabbitMqEventBus(
        this IServiceCollection services,
        IConfiguration configuration,
        string connectionName)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        if (string.IsNullOrWhiteSpace(connectionName))
        {
            throw new ArgumentException("A connection string name is required.", nameof(connectionName));
        }

        var connectionString = configuration["RABBITMQ_URL"];
        if (string.IsNullOrWhiteSpace(connectionString))
            connectionString = configuration.GetConnectionString(connectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Set RABBITMQ_URL or connection string '{connectionName}'.");

        var connectionUri = new System.Uri(connectionString, System.UriKind.Absolute);
        services.AddSingleton<IConnection>(_ =>
        {
            var factory = new ConnectionFactory
            {
                Uri = connectionUri,
                DispatchConsumersAsync = true
            };

            return factory.CreateConnection();
        });

        services.AddOpenTelemetry()
            .WithTracing(tracing => tracing.AddSource(RabbitMQTelemetry.ActivitySourceName));

        services.Configure<EventBusOptions>(configuration.GetSection(SectionName));

        services.AddSingleton<RabbitMQTelemetry>();
        services.AddSingleton<IEventBus, RabbitMQEventBus>();
        services.AddSingleton<IHostedService>(
            serviceProvider => (RabbitMQEventBus)serviceProvider.GetRequiredService<IEventBus>());

        return new EventBusBuilder(services);
    }

    private sealed class EventBusBuilder : IEventBusBuilder
    {
        public IServiceCollection Services { get; }

        public EventBusBuilder(IServiceCollection services)
        {
            Services = services;
        }
    }
}
