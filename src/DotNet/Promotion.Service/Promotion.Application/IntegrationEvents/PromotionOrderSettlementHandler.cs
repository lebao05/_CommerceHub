using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using Promotion.Application.Abstractions;

namespace Promotion.Application.IntegrationEvents;

public sealed class PromotionOrderSettlementHandler(IPromotionOrderSessionFactory sessions)
    : IIntegrationEventHandler<OrderCancelledIntegrationEvent>,
      IIntegrationEventHandler<PaymentCompletedIntegrationEvent>
{
    Task IIntegrationEventHandler.Handle(IntegrationEvent message) => message switch
    {
        OrderCancelledIntegrationEvent cancelled => Handle(cancelled),
        PaymentCompletedIntegrationEvent paid => Handle(paid),
        _ => Task.CompletedTask
    };

    public Task Handle(OrderCancelledIntegrationEvent message) => SettleAsync(message.OrderId, false);

    public Task Handle(PaymentCompletedIntegrationEvent message) => SettleAsync(message.OrderId, true);

    private async Task SettleAsync(Guid orderId, bool redeem)
    {
        await using var session = await sessions.BeginAsync(orderId, CancellationToken.None);
        var status = redeem ? "redeemed" : "released";
        var existing = await session.GetSettlementAsync(orderId, CancellationToken.None);
        if (existing == status)
        {
            await session.CommitAsync(CancellationToken.None);
            return;
        }
        if (existing is not null)
            throw new InvalidOperationException("Conflicting promotion settlement.");

        await session.SettleReservationAsync(orderId, status, CancellationToken.None);
        await session.CommitAsync(CancellationToken.None);
    }
}
