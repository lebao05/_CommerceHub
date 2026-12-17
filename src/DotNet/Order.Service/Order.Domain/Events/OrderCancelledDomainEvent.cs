using BuildingBlocks.Core.Domain;

namespace Order.Domain.Events;

/// <summary>
/// Raised when an order is cancelled. Carries only the order id: the outbox serializes this
/// event, and a whole aggregate would drag its entity graph along with it.
/// </summary>
public sealed class OrderCancelledDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public string? Reason { get; }

    public OrderCancelledDomainEvent(Guid orderId, string? reason)
    {
        OrderId = orderId;
        Reason = reason;
    }
}
