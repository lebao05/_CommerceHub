using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>Inbound: Merchandise reserved stock for the order.</summary>
public sealed record InventoryReservedIntegrationEvent(
    Guid OrderId,
    Guid ReservationId) : IntegrationEvent;
