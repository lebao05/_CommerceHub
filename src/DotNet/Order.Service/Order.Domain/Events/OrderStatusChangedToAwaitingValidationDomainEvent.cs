using BuildingBlocks.Core.Domain;
using Order.Domain.Events;

namespace Order.Domain.Events;

/// <summary>
/// Raised when the order moves to AwaitingValidation, i.e. stock has to be checked.
/// Carries a flat snapshot of the lines rather than <c>OrderItem</c> entities so the event
/// survives outbox serialization and can be consumed by an inventory service.
/// </summary>
public sealed class OrderStatusChangedToAwaitingValidationDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public IReadOnlyList<OrderItemEventData> OrderItems { get; }

    public OrderStatusChangedToAwaitingValidationDomainEvent(
        Guid orderId,
        IReadOnlyList<OrderItemEventData> orderItems)
    {
        OrderId = orderId;
        OrderItems = orderItems.ToArray();
    }
}
