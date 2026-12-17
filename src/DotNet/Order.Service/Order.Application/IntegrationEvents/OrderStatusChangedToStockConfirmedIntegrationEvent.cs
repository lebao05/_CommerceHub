using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>
/// Outbound: stock was confirmed for the order. Downstream services (payment, shipping) use it
/// to continue the saga.
/// </summary>
public sealed record OrderStatusChangedToStockConfirmedIntegrationEvent(
    Guid OrderId) : IntegrationEvent, IRequiresSubscriber;
