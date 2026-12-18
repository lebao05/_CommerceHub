using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>Inbound: Merchandise could not reserve stock, so the order has to fail or cancel.</summary>
public sealed record InventoryReservationFailedIntegrationEvent(
    Guid OrderId,
    string Reason) : IntegrationEvent;
