using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Promotion.Application.IntegrationEvents;
using Promotion.Domain.Events;

namespace Promotion.Infrastructure.Eventing;

public sealed class PromotionDecisionEventHandler(IEventBus bus) : INotificationHandler<EventWrapper>
{
    public Task Handle(EventWrapper notification, CancellationToken cancellationToken) => notification.Event switch
    {
        PromotionReservedSuccessfullyDomainEvent reserved => bus.PublishAsync(
            new OrderPromotionValidatedIntegrationEvent(reserved.OrderId, reserved.PromotionId,
                reserved.ReservationId, reserved.DiscountAmount, reserved.ExpiresAt)),
        PromotionRejectedDomainEvent rejected => bus.PublishAsync(
            new OrderPromotionRejectedIntegrationEvent(rejected.OrderId, "Promotion rejected.")),
        PromotionNotAppliedDomainEvent notApplied => bus.PublishAsync(
            new OrderPromotionValidatedIntegrationEvent(notApplied.OrderId, null, null, 0, null)),
        _ => Task.CompletedTask
    };
}
