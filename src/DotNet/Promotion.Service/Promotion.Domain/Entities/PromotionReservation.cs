using BuildingBlocks.Core.Domain;
using Promotion.Domain.Events;

namespace Promotion.Domain.Entities;

public sealed class PromotionReservation : EntityRootBase
{
    public Guid PromotionId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public string Status { get; private set; } = "held";
    public DateTime ExpiresAt { get; private set; }

    private PromotionReservation() { }

    public PromotionReservation(Guid id, Guid promotionId, Guid orderId, Guid customerId,
        decimal discountAmount, DateTime expiresAt)
    {
        Id = id; PromotionId = promotionId; OrderId = orderId; CustomerId = customerId;
        DiscountAmount = discountAmount; ExpiresAt = expiresAt;
        AddDomainEvent(new PromotionReservedSuccessfullyDomainEvent(orderId, promotionId, id,
            discountAmount, expiresAt));
    }

    public void Redeem()
    {
        if (Status != "held") return;
        Status = "redeemed";
    }

    public void Release()
    {
        if (Status != "held") return;
        Status = "released";
    }
}
