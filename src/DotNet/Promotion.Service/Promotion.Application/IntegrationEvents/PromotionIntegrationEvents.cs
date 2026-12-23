using BuildingBlocks.Application.EventBus.Events;
using Promotion.Domain;

namespace Promotion.Application.IntegrationEvents;

// Wire names and properties match the Order.Service contracts.
public sealed record OrderStatusChangedToSubmittedIntegrationEvent(Guid OrderId, Guid CustomerId,
    string? CouponCode, PromotionLine[] Lines) : IntegrationEvent;
public sealed record OrderPromotionValidatedIntegrationEvent(Guid OrderId, Guid? PromotionId,
    Guid? ReservationId, decimal DiscountAmount, DateTime? ExpiresAt) : IntegrationEvent, IRequiresSubscriber;
public sealed record OrderPromotionRejectedIntegrationEvent(Guid OrderId, string Reason)
    : IntegrationEvent, IRequiresSubscriber;
public sealed record OrderCancelledIntegrationEvent(Guid OrderId, string? Reason) : IntegrationEvent;
public sealed record PaymentCompletedIntegrationEvent(Guid OrderId, Guid PaymentId, string? TransactionId,
    decimal Amount) : IntegrationEvent;
