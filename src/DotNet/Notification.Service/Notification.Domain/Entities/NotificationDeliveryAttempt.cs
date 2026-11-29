using BuildingBlocks.Core.Domain;
using Notification.Domain.Enums;

namespace Notification.Domain.Entities;

public class NotificationDeliveryAttempt : EntityBase
{
    public Guid NotificationId { get; private set; }
    public int AttemptNumber { get; private set; }
    public string Provider { get; private set; } = string.Empty;
    public DeliveryAttemptStatus Status { get; private set; }
    public string? ProviderMessageId { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private NotificationDeliveryAttempt() { }

    internal static NotificationDeliveryAttempt Start(Guid notificationId, int attemptNumber, string provider)
    {
        if (notificationId == Guid.Empty)
        {
            throw new ArgumentException("A notification is required.", nameof(notificationId));
        }

        if (attemptNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(attemptNumber), "Attempt number must be positive.");
        }

        if (string.IsNullOrWhiteSpace(provider))
        {
            throw new ArgumentException("A provider is required.", nameof(provider));
        }

        return new NotificationDeliveryAttempt
        {
            NotificationId = notificationId,
            AttemptNumber = attemptNumber,
            Provider = provider.Trim(),
            Status = DeliveryAttemptStatus.InProgress,
            StartedAt = DateTime.UtcNow
        };
    }

    public void CompleteSuccessfully(string? providerMessageId = null)
    {
        EnsureInProgress();
        Status = DeliveryAttemptStatus.Succeeded;
        ProviderMessageId = NormalizeOptional(providerMessageId);
        CompletedAt = DateTime.UtcNow;
        Updated = CompletedAt;
    }

    public void CompleteWithFailure(string? errorCode, string errorMessage)
    {
        EnsureInProgress();
        if (string.IsNullOrWhiteSpace(errorMessage))
        {
            throw new ArgumentException("An error message is required.", nameof(errorMessage));
        }

        Status = DeliveryAttemptStatus.Failed;
        ErrorCode = NormalizeOptional(errorCode);
        ErrorMessage = errorMessage.Trim();
        CompletedAt = DateTime.UtcNow;
        Updated = CompletedAt;
    }

    private void EnsureInProgress()
    {
        if (Status != DeliveryAttemptStatus.InProgress)
        {
            throw new InvalidOperationException("A completed delivery attempt cannot be changed.");
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
