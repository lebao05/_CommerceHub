using BuildingBlocks.Core.Domain;

namespace Promotion.Domain.Events;

public sealed class PromotionReservedSuccessfullyDomainEvent(Guid orderId, Guid promotionId,
    Guid reservationId, decimal discountAmount, DateTime expiresAt) : EventBase
{
    public Guid OrderId { get; } = orderId;
    public Guid PromotionId { get; } = promotionId;
    public Guid ReservationId { get; } = reservationId;
    public decimal DiscountAmount { get; } = discountAmount;
    public DateTime ExpiresAt { get; } = expiresAt;
}
