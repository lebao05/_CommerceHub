using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using Promotion.Application.Abstractions;
using Promotion.Domain.Events;

namespace Promotion.Application.IntegrationEvents;

public sealed class SubmittedOrderHandler(IPromotionOrderSessionFactory sessions)
    : IIntegrationEventHandler<OrderStatusChangedToSubmittedIntegrationEvent>
{
    public async Task Handle(OrderStatusChangedToSubmittedIntegrationEvent message)
    {
        await using var session = await sessions.BeginAsync(message.OrderId, CancellationToken.None);
        if (await session.HasDecisionOrSettlementAsync(message.OrderId, CancellationToken.None))
        {
            await session.CommitAsync(CancellationToken.None);
            return;
        }

        IntegrationEvent decision;
        if (message.CustomerId == Guid.Empty || message.Lines is null || message.Lines.Length == 0 ||
            message.Lines.Any(line => line.ProductId == Guid.Empty || line.CategoryIds is null ||
                                      line.Quantity <= 0 || line.UnitPrice < 0))
        {
            decision = new OrderPromotionRejectedIntegrationEvent(message.OrderId, "Invalid promotion request.");
        }
        else
        {
            try
            {
                var reservation = await session.ReserveAsync(new ReservePromotionRequest(message.OrderId,
                    message.CustomerId, message.CouponCode, message.Lines), CancellationToken.None);
                decision = new OrderPromotionValidatedIntegrationEvent(message.OrderId, reservation?.PromotionId,
                    reservation?.Id, reservation?.DiscountAmount ?? 0, reservation?.ExpiresAt);
            }
            catch (InvalidOperationException exception)
            {
                decision = new OrderPromotionRejectedIntegrationEvent(message.OrderId, exception.Message);
            }
        }

        var domainEvent = decision switch
        {
            OrderPromotionValidatedIntegrationEvent accepted => new PromotionDecisionRecordedDomainEvent(
                accepted.OrderId, true, accepted.PromotionId, accepted.ReservationId,
                accepted.DiscountAmount, accepted.ExpiresAt, null),
            OrderPromotionRejectedIntegrationEvent rejected => new PromotionDecisionRecordedDomainEvent(
                rejected.OrderId, false, null, null, 0, null, rejected.Reason),
            _ => throw new InvalidOperationException("Unknown promotion decision.")
        };

        await session.SaveDecisionAsync(message.OrderId, decision, domainEvent, CancellationToken.None);
        await session.CommitAsync(CancellationToken.None);
    }
}
