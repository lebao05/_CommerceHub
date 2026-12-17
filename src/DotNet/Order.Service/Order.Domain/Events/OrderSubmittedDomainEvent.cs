using BuildingBlocks.Core.Domain;

namespace Order.Domain.Events;

public sealed class OrderSubmittedDomainEvent : EventBase, IScheduledDomainEvent
{
    public Guid OrderId { get; }
    public DateTime DueAt { get; }

    public OrderSubmittedDomainEvent(Guid orderId, DateTime dueAt)
    {
        OrderId = orderId;
        DueAt = dueAt;
    }
}