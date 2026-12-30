using Promotion.Domain;

namespace Promotion.Application;

public sealed class PromotionCodeConflictException() : Exception("Coupon code already exists.");

public sealed record ReservePromotionRequest(Guid OrderId, Guid CustomerId, string? Code, PromotionLine[] Lines);
public sealed record PromotionReservation(Guid Id, Guid PromotionId, decimal DiscountAmount, DateTime ExpiresAt);

public sealed record AvailablePromotion(Guid Id, string Name, string Code, string DiscountType,
    decimal DiscountValue, decimal? MinimumOrderAmount, decimal? MaximumDiscountAmount,
    DateTime StartAt, DateTime EndAt, Guid[] CategoryIds, Guid[] ProductIds);
