using Promotion.Domain;

namespace Promotion.Application;

public sealed record ReservePromotionRequest(Guid OrderId, Guid CustomerId, string? Code, PromotionLine[] Lines);
public sealed record PromotionReservation(Guid Id, Guid PromotionId, decimal DiscountAmount, DateTime ExpiresAt);
