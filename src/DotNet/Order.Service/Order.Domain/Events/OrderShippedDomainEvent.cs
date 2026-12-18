using BuildingBlocks.Core.Domain;
using OrderAggregate = Order.Domain.Entities.Order;

namespace Order.Domain.Events;

public sealed class OrderShippedDomainEvent : EventBase
{
    public OrderAggregate Order { get; }

    public OrderShippedDomainEvent(OrderAggregate order)
    {
        Order = order;
    }
}
