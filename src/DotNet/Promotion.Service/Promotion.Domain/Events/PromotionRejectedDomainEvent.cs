using BuildingBlocks.Core.Domain;

namespace Promotion.Domain.Events;

public sealed class PromotionRejectedDomainEvent(Guid orderId) : EventBase
{
    public Guid OrderId { get; } = orderId;
}
