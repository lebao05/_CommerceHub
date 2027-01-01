using BuildingBlocks.Application.EventBus.Abstractions;
using Cart.Application.Abstractions;
using Cart.Domain;
using BuildingBlocks.Core.Repositories;
using Cart.Application.IntegrationEvents;

namespace Cart.Infrastructure.Eventing;

public sealed class OrderSubmittedCartIntegrationEventHandler(ICartRepository carts, IUnitOfWork unitOfWork)
    : IIntegrationEventHandler<OrderSubmittedCartIntegrationEvent>
{
    public async Task Handle(OrderSubmittedCartIntegrationEvent message)
    {
        var cart = await carts.GetAsync(message.CustomerId);
        if (cart is null) return;
        var productIds = (message.ProductIds ?? []).ToHashSet();
        var variantIds = (message.VariantIds ?? []).ToHashSet();
        if (!cart.RemoveItems(productIds, variantIds)) return;
        await unitOfWork.SaveChangesAsync();
    }
}
