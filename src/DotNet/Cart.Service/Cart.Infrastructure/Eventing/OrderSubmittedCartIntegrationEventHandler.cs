using BuildingBlocks.Application.EventBus.Abstractions;
using Cart.Domain;
using Order.Application.IntegrationEvents;

namespace Cart.Infrastructure.Eventing;

public sealed class OrderSubmittedCartIntegrationEventHandler(ICartRepository carts)
    : IIntegrationEventHandler<OrderSubmittedCartIntegrationEvent>
{
    public async Task Handle(OrderSubmittedCartIntegrationEvent message)
    {
        var cart = await carts.GetAsync(message.CustomerId);
        if (cart is not null) await carts.DeleteAsync(cart);
    }
}
