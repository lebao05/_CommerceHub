using BuildingBlocks.Application.EventBus.Events;

namespace BuildingBlocks.Application.EventBus.Abstractions;

public interface IEventBus
{
    Task PublishAsync(IntegrationEvent @event);
}