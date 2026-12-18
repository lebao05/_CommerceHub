using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record OrderPromotionValidatedIntegrationEvent(Guid OrderId, Guid? PromotionId,
    Guid? ReservationId, decimal DiscountAmount, DateTime? ExpiresAt) : IntegrationEvent;

public sealed record OrderPromotionRejectedIntegrationEvent(Guid OrderId, string Reason) : IntegrationEvent;
