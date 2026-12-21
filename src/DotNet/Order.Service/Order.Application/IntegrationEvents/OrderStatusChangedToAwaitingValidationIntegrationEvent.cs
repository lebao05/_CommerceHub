using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>
/// Outbound: the order has been submitted and its lines are ready to be validated against stock.
/// Consumed by the inventory owner (Merchandise).
/// </summary>
public sealed record OrderStatusChangedToAwaitingValidationIntegrationEvent(
    Guid OrderId,
    IReadOnlyList<OrderItemIntegrationData> Items) : IntegrationEvent, IRequiresSubscriber;
