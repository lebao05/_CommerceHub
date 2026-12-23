using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>
/// Published when checkout submits an order so Cart.Service can clear the customer's cart.
/// </summary>
public sealed record OrderSubmittedCartIntegrationEvent(Guid OrderId, Guid CustomerId)
    : IntegrationEvent, IRequiresSubscriber;
