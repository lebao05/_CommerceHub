using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>
/// Inbound: at least one line of the order has no stock. Consumed by the Order service to
/// cancel the order.
/// </summary>
public sealed record OrderStockRejectedIntegrationEvent(
    Guid OrderId,
    string? Reason) : IntegrationEvent;
