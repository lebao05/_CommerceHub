using BuildingBlocks.Application.EventBus.Events;

namespace Order.Application.IntegrationEvents;

public sealed record PaymentStatusChangedIntegrationEvent(
    Guid PaymentId,
    Guid OrderId,
    string Provider,
    string Status,
    decimal Amount,
    string Currency,
    string? ProviderChargeId,
    string? FailureReason,
    DateTime OccurredAt) : IntegrationEvent;
