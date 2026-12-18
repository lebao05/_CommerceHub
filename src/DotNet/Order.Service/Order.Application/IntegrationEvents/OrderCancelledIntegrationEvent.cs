using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>
/// Outbound: the order was cancelled (explicitly or through compensation). Inventory and payment
/// consumers use it to release the reservation and void the payment.
/// </summary>
public sealed record OrderCancelledIntegrationEvent(
    Guid OrderId,
    string? Reason) : IntegrationEvent, IRequiresSubscriber;
