using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record PaymentCompletedIntegrationEvent(
    Guid OrderId,
    Guid PaymentId,
    string? TransactionId,
    decimal Amount) : IntegrationEvent, IRequiresSubscriber;
