using BuildingBlocks.Core.Domain;
using Order.Domain.Entities;

namespace Order.Domain.Events;

public sealed class BuyerAndPaymentMethodVerifiedDomainEvent : EventBase
{
    public Guid CustomerId { get; }
    public Payment Payment { get; }
    public Guid OrderId { get; }

    public BuyerAndPaymentMethodVerifiedDomainEvent(
        Guid customerId,
        Payment payment,
        Guid orderId)
    {
        CustomerId = customerId;
        Payment = payment;
        OrderId = orderId;
    }
}
