using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

/// <summary>Published when an order is placed; consumed by Merchandise to reserve stock.</summary>
public sealed record OrderStartedIntegrationEvent(
    Guid OrderId,
    Guid CustomerId,
    string Channel,
    DateTime PlacedAt) : IntegrationEvent;
