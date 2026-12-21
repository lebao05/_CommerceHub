using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record OrderDeliveredIntegrationEvent(
    Guid OrderId,
    DateTime DeliveredAt,
    string? SignedBy) : IntegrationEvent;
