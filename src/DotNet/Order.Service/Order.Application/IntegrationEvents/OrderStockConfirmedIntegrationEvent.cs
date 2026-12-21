using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>
/// Inbound: stock was confirmed for every line of the order. Consumed by the Order service to
/// move the order to StockConfirmed.
/// </summary>
public sealed record OrderStockConfirmedIntegrationEvent(
    Guid OrderId) : IntegrationEvent;
