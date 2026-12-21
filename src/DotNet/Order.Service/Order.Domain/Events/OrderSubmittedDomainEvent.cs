using BuildingBlocks.Core.Domain;

namespace Order.Domain.Events;

public sealed class OrderSubmittedDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public Guid CustomerId { get; }
    public string? CouponCode { get; }
    public IReadOnlyList<OrderPromotionLine> Lines { get; }

    public OrderSubmittedDomainEvent(Guid orderId, Guid customerId, string? couponCode,
        IReadOnlyList<OrderPromotionLine> lines)
    {
        OrderId = orderId;
        CustomerId = customerId;
        CouponCode = couponCode;
        Lines = lines;
    }
}

public sealed record OrderPromotionLine(Guid ProductId, decimal UnitPrice, decimal Quantity, Guid[] CategoryIds);
