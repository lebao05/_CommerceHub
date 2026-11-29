using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record OrderStartedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    string Channel,
    DateTime PlacedAt) : IntegrationEvent;

public sealed record OrderStatusChangedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    string Status,
    decimal GrandTotal,
    IReadOnlyList<OrderItemIntegrationData> Items,
    string? CancelReason,
    DateTime OccurredAt) : IntegrationEvent;

public sealed record PaymentStatusChangedIntegrationEvent(
    Guid PaymentId,
    Guid OrderId,
    string Provider,
    string Status,
    decimal Amount,
    string Currency,
    string? ProviderChargeId,
    string? FailureReason,
    DateTime OccurredAt) : IntegrationEvent;

public sealed record ShipmentStatusChangedIntegrationEvent(
    Guid ShipmentId,
    Guid OrderId,
    string Status,
    string? Carrier,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    decimal ShippingFee,
    DateTime OccurredAt) : IntegrationEvent;

public sealed record OrderItemIntegrationData(
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice);
