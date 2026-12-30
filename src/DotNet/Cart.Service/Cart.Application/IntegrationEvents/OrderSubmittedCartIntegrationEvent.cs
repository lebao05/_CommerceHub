using BuildingBlocks.Application.EventBus.Events;

namespace Cart.Application.IntegrationEvents;

/// <summary>Identifies purchased products and variants for removal from the customer's cart.</summary>
public sealed record OrderSubmittedCartIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    Guid[]? ProductIds = null,
    Guid[]? VariantIds = null)
    : IntegrationEvent, IRequiresSubscriber;
