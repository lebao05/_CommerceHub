using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Promotion.Domain.Events;
using Promotion.Application.IntegrationEvents;

namespace Promotion.Infrastructure.Eventing;

public sealed class PromotionDecisionOutboxHandler(IEventBus bus) : INotificationHandler<EventWrapper>
{
    public Task Handle(EventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not PromotionDecisionRecordedDomainEvent decision) return Task.CompletedTask;
        IntegrationEvent message = decision.Accepted
            ? new OrderPromotionValidatedIntegrationEvent(decision.OrderId, decision.PromotionId,
                decision.ReservationId, decision.DiscountAmount, decision.ExpiresAt)
            : new OrderPromotionRejectedIntegrationEvent(decision.OrderId, decision.RejectionReason ?? "Promotion rejected.");
        return bus.PublishAsync(message);
    }
}
