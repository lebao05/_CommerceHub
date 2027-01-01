using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using Promotion.Application.Abstractions;
using BuildingBlocks.Core.Repositories;

namespace Promotion.Application.IntegrationEvents;

public sealed class PromotionOrderSettlementHandler(IPromotionRepository promotions, IUnitOfWork unitOfWork)
    : IIntegrationEventHandler<OrderCancelledIntegrationEvent>
{
    Task IIntegrationEventHandler.Handle(IntegrationEvent message) => message switch
    {
        OrderCancelledIntegrationEvent cancelled => Handle(cancelled),
        _ => Task.CompletedTask
    };

    public Task Handle(OrderCancelledIntegrationEvent message) => ReleaseAsync(message.OrderId);

    private async Task ReleaseAsync(Guid orderId)
    {
        await promotions.SettleReservationAsync(orderId, "released", CancellationToken.None);
        await unitOfWork.SaveChangesAsync(CancellationToken.None);
    }
}
