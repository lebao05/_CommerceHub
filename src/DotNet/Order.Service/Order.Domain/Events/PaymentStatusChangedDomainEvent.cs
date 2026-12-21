using BuildingBlocks.Core.Domain;
using Order.Domain.Enums;

namespace Order.Domain.Events;

public sealed class PaymentStatusChangedDomainEvent : EventBase
{
    public Guid PaymentId { get; }
    public Guid OrderId { get; }
    public PaymentProvider Provider { get; }
    public PaymentStatus Status { get; }
    public decimal Amount { get; }
    public string Currency { get; }
    public string? ProviderChargeId { get; }
    public string? FailureReason { get; }
    public DateTime OccurredAt { get; }

    public PaymentStatusChangedDomainEvent(
        Guid paymentId,
        Guid orderId,
        PaymentProvider provider,
        PaymentStatus status,
        decimal amount,
        string currency,
        string? providerChargeId,
        string? failureReason,
        DateTime occurredAt)
    {
        PaymentId = paymentId;
        OrderId = orderId;
        Provider = provider;
        Status = status;
        Amount = amount;
        Currency = currency;
        ProviderChargeId = providerChargeId;
        FailureReason = failureReason;
        OccurredAt = occurredAt;
    }
}
