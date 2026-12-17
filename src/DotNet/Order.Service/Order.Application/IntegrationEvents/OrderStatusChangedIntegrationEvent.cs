using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record OrderStatusChangedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    string Status,
    decimal GrandTotal,
    IReadOnlyList<OrderItemIntegrationData> Items,
    string? CancelReason,
    DateTime OccurredAt) : IntegrationEvent;
