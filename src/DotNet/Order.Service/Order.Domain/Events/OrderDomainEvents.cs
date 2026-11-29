using BuildingBlocks.Core.Domain;
using Order.Domain.Enums;

namespace Order.Domain.Events;

public sealed class OrderStartedDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public Guid CustomerId { get; }
    public OrderChannel Channel { get; }
    public DateTime PlacedAt { get; }

    public OrderStartedDomainEvent(
        Guid orderId,
        Guid customerId,
        OrderChannel channel,
        DateTime placedAt)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Channel = channel;
        PlacedAt = placedAt;
    }
}

public sealed class OrderStatusChangedDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public Guid CustomerId { get; }
    public OrderStatus Status { get; }
    public decimal GrandTotal { get; }
    public IReadOnlyList<OrderItemEventData> Items { get; }
    public string? CancelReason { get; }
    public DateTime OccurredAt { get; }

    public OrderStatusChangedDomainEvent(
        Guid orderId,
        Guid customerId,
        OrderStatus status,
        decimal grandTotal,
        IReadOnlyList<OrderItemEventData> items,
        string? cancelReason,
        DateTime occurredAt)
    {
        OrderId = orderId;
        CustomerId = customerId;
        Status = status;
        GrandTotal = grandTotal;
        Items = items;
        CancelReason = cancelReason;
        OccurredAt = occurredAt;
    }
}

public sealed record OrderItemEventData(
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice);

public sealed class PaymentStatusChangedDomainEvent : EventBase
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public PaymentProvider Provider { get; }
    public PaymentStatus Status { get; }
    public decimal Amount { get; }
    public string Currency { get; }
    public string? ProviderChargeId { get; }
    public string? FailureReason { get; }
    public DateTime OccurredAt { get; }

    public PaymentStatusChangedDomainEvent(
        Guid paymentId,
        Guid orderId,
        PaymentProvider provider,
        PaymentStatus status,
        decimal amount,
        string currency,
        string? providerChargeId,
        string? failureReason,
        DateTime occurredAt)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        Provider = provider;
        Status = status;
        Amount = amount;
        Currency = currency;
        ProviderChargeId = providerChargeId;
        FailureReason = failureReason;
        OccurredAt = occurredAt;
    }
}

public sealed class ShipmentStatusChangedDomainEvent : EventBase
{
    public Guid ShipmentId { get; }
    public Guid OrderId { get; }
    public ShipmentStatus Status { get; }
    public string? Carrier { get; }
    public DateTime? ShippedAt { get; }
    public DateTime? DeliveredAt { get; }
    public decimal ShippingFee { get; }
    public DateTime OccurredAt { get; }

    public ShipmentStatusChangedDomainEvent(
        Guid shipmentId,
        Guid orderId,
        ShipmentStatus status,
        string? carrier,
        DateTime? shippedAt,
        DateTime? deliveredAt,
        decimal shippingFee,
        DateTime occurredAt)
    {
        ShipmentId = shipmentId;
        OrderId = orderId;
        Status = status;
        Carrier = carrier;
        ShippedAt = shippedAt;
        DeliveredAt = deliveredAt;
        ShippingFee = shippingFee;
        OccurredAt = occurredAt;
    }
}
