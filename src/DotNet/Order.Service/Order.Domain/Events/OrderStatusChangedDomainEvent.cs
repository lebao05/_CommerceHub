using BuildingBlocks.Core.Domain;
using Order.Domain.Enums;

namespace Order.Domain.Events;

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
