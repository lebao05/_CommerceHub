using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record GracePeriodConfirmedIntegrationEvent(Guid OrderId) : IntegrationEvent, IRequiresSubscriber;
