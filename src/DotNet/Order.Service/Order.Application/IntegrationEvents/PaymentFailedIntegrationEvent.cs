using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record PaymentFailedIntegrationEvent(
    Guid OrderId,
    Guid PaymentId,
    string Reason) : IntegrationEvent;
