using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using BuildingBlocks.Application.EventBus;
using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using BuildingBlocks.Application.EventBus.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

public static class EventBusBuilderExtensions
{
    public static IEventBusBuilder ConfigureJsonOptions(
        this IEventBusBuilder eventBusBuilder,
        Action<JsonSerializerOptions> configure)
    {
        eventBusBuilder.Services.Configure<EventBusSubscriptionInfo>(options =>
        {
            configure(options.JsonSerializerOptions);
        });

        return eventBusBuilder;
    }

    public static IEventBusBuilder AddSubscription<
        T,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TH>(
        this IEventBusBuilder eventBusBuilder)
        where T : IntegrationEvent
        where TH : class, IIntegrationEventHandler<T>
    {
        eventBusBuilder.Services.AddTransient<TH>();

        eventBusBuilder.Services.Configure<EventBusSubscriptionInfo>(options =>
        {
            options.EventTypes[typeof(T).Name] = typeof(T);

            if (options.HandlerTypes.TryGetValue(typeof(T), out var handlerTypes))
            {
                if (!handlerTypes.Add(typeof(TH)))
                {
                    throw new InvalidOperationException(
                        $"Handler Type {typeof(TH).GetGenericTypeName()} already registered for '{typeof(T)}'");
                }
            }
            else
            {
                options.HandlerTypes[typeof(T)] = new HashSet<Type> { typeof(TH) };
            }
        });

        return eventBusBuilder;
    }
}