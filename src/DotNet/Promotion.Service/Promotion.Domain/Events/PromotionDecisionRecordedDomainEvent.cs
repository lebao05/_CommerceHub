using BuildingBlocks.Core.Domain;

namespace Promotion.Domain.Events;

public sealed class PromotionDecisionRecordedDomainEvent(Guid orderId, bool accepted, Guid? promotionId,
    Guid? reservationId, decimal discountAmount, DateTime? expiresAt, string? rejectionReason) : EventBase
{
    public Guid OrderId { get; } = orderId;
    public bool Accepted { get; } = accepted;
    public Guid? PromotionId { get; } = promotionId;
    public Guid? ReservationId { get; } = reservationId;
    public decimal DiscountAmount { get; } = discountAmount;
    public DateTime? ExpiresAt { get; } = expiresAt;
    public string? RejectionReason { get; } = rejectionReason;
}
