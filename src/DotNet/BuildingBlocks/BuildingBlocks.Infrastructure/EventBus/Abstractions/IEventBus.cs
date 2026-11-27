using BuildingBlocks.Infrastructure.EventBus.Events;

namespace BuildingBlocks.Infrastructure.EventBus.Abstractions;

public interface IEventBus
{
    Task PublishAsync(IntegrationEvent @event);
}