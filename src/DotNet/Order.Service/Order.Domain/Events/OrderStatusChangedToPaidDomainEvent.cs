using BuildingBlocks.Core.Domain;
using Order.Domain.Entities;

namespace Order.Domain.Events;

public sealed class OrderStatusChangedToPaidDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public IEnumerable<OrderItem> OrderItems { get; }
    public OrderStatusChangedToPaidDomainEvent(
        Guid orderId,
        IEnumerable<OrderItem> orderItems)
    {
        OrderId = orderId;
        OrderItems = orderItems;
    }
}
