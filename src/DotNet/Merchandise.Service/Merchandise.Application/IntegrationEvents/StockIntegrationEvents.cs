using BuildingBlocks.Application.EventBus.Events;

namespace Merchandise.Application.IntegrationEvents;

// Wire contracts use the same routing names and JSON fields as Order.
public sealed record StockOrderItem(Guid ProductId, Guid VariantId, string ProductName,
    decimal Quantity, decimal UnitPrice);
public sealed record OrderStatusChangedToAwaitingValidationIntegrationEvent(
    Guid OrderId, IReadOnlyList<StockOrderItem> Items) : IntegrationEvent;
public sealed record OrderStockConfirmedIntegrationEvent(Guid OrderId) : IntegrationEvent, IRequiresSubscriber;
public sealed record OrderStockRejectedIntegrationEvent(Guid OrderId, string? Reason) : IntegrationEvent, IRequiresSubscriber;
// Only these fields are needed from the order status message.
public sealed record OrderStatusChangedIntegrationEvent(Guid OrderId, string Status) : IntegrationEvent;
