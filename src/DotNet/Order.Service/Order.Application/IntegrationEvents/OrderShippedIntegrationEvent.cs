using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record OrderShippedIntegrationEvent(
    Guid OrderId,
    DateTime ShippedAt,
    DateTime? EstimatedDelivery) : IntegrationEvent;
