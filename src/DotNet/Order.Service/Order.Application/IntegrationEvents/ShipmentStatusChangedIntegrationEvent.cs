using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record ShipmentStatusChangedIntegrationEvent(
    Guid ShipmentId,
    Guid OrderId,
    string Status,
    string? Carrier,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    decimal ShippingFee,
    DateTime OccurredAt) : IntegrationEvent;
