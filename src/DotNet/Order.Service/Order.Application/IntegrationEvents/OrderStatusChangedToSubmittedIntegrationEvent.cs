using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record OrderStatusChangedToSubmittedIntegrationEvent(Guid OrderId, Guid CustomerId,
    string? CouponCode, IReadOnlyList<PromotionOrderLine> Lines)
    : IntegrationEvent, IRequiresSubscriber;

public sealed record PromotionOrderLine(decimal UnitPrice, decimal Quantity, Guid[] CategoryIds);
