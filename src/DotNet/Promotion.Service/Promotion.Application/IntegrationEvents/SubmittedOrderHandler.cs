using Promotion.Application.Abstractions;
using BuildingBlocks.Core.Repositories;
using BuildingBlocks.Application.EventBus.Abstractions;

namespace Promotion.Application.IntegrationEvents;

public sealed class SubmittedOrderHandler(IPromotionRepository promotions, IUnitOfWork unitOfWork)
    : IIntegrationEventHandler<OrderStatusChangedToSubmittedIntegrationEvent>
{
    public async Task Handle(OrderStatusChangedToSubmittedIntegrationEvent message)
    {
        if (message.CustomerId == Guid.Empty || message.Lines is null || message.Lines.Length == 0 ||
            message.Lines.Any(line => line.ProductId == Guid.Empty || line.CategoryIds is null ||
                                      line.Quantity <= 0 || line.UnitPrice < 0))
        {
            await promotions.StageRejectionAsync(message.OrderId, CancellationToken.None);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            return;
        }

        try
        {
            var reservation = await promotions.ReserveAsync(new ReservePromotionRequest(message.OrderId,
                message.CustomerId, message.CouponCode, message.Lines), CancellationToken.None);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            if (reservation is null)
            {
                await promotions.StageNotAppliedAsync(message.OrderId, CancellationToken.None);
                await unitOfWork.SaveChangesAsync(CancellationToken.None);
            }
        }
        catch (InvalidOperationException)
        {
            await promotions.StageRejectionAsync(message.OrderId, CancellationToken.None);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
