using BuildingBlocks.Core.Domain;

namespace Promotion.Domain.Entities;

public sealed class PromotionReservation : EntityBase
{
    public Guid PromotionId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid CustomerId { get; private set; }
    public string RequestHash { get; private set; } = string.Empty;
    public decimal DiscountAmount { get; private set; }
    public string Status { get; private set; } = "held";
    public DateTime ExpiresAt { get; private set; }

    private PromotionReservation() { }

    public PromotionReservation(Guid id, Guid promotionId, Guid orderId, Guid customerId,
        string requestHash, decimal discountAmount, DateTime expiresAt)
    {
        Id = id; PromotionId = promotionId; OrderId = orderId; CustomerId = customerId;
        RequestHash = requestHash; DiscountAmount = discountAmount; ExpiresAt = expiresAt;
    }

    public void Redeem() => Status = "redeemed";
    public void Release() => Status = "released";
}
