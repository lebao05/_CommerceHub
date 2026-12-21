using BuildingBlocks.Core.Domain;

namespace Order.Domain.Events;

public sealed class OrderStatusChangedToStockConfirmedDomainEvent : EventBase
{
    public Guid OrderId { get; }

    public OrderStatusChangedToStockConfirmedDomainEvent(Guid orderId)
    {
        OrderId = orderId;
    }
}
