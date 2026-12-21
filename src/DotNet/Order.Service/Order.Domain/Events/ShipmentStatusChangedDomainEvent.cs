using BuildingBlocks.Core.Domain;
using Order.Domain.Enums;

namespace Order.Domain.Events;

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
