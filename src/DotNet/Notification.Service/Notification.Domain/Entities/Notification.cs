using BuildingBlocks.Core.Domain;
using Notification.Domain.Enums;

namespace Notification.Domain.Entities;

public class Notification : EntityBase
{
    public Guid? RecipientUserId { get; private set; }
    public string RecipientAddress { get; private set; } = string.Empty;
    public string? RecipientName { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public NotificationChannel Channel { get; private set; }
    public NotificationStatus Status { get; private set; }
    public Guid? TemplateId { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public string? Subject { get; private set; }
    public string? Title { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public string? PayloadJson { get; private set; }
    public bool IsSecuritySensitive { get; private set; }
    public int RetryCount { get; private set; }
    public DateTime? ScheduledAt { get; private set; }
    public DateTime? NextAttemptAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }
    public string? ProviderMessageId { get; private set; }
    public string? FailureReason { get; private set; }

    private readonly List<NotificationDeliveryAttempt> _deliveryAttempts = new();
    public IReadOnlyCollection<NotificationDeliveryAttempt> DeliveryAttempts => _deliveryAttempts.AsReadOnly();

    private Notification() { }

    public static Notification Queue(
        Guid? recipientUserId,
        string recipientAddress,
        string category,
        NotificationChannel channel,
        string body,
        Guid? templateId = null,
        string? recipientName = null,
        string? idempotencyKey = null,
        string? subject = null,
        string? title = null,
        string? payloadJson = null,
        bool isSecuritySensitive = false,
        DateTime? scheduledAt = null)
    {
        RequireText(recipientAddress, nameof(recipientAddress));
        RequireText(category, nameof(category));
        RequireText(body, nameof(body));
        if (!Enum.IsDefined(channel))
        {
            throw new ArgumentOutOfRangeException(nameof(channel));
        }

        EnsureUtc(scheduledAt, nameof(scheduledAt));

        return new Notification
        {
            RecipientUserId = recipientUserId,
            RecipientAddress = recipientAddress.Trim(),
            RecipientName = NormalizeOptional(recipientName),
            Category = category.Trim(),
            Channel = channel,
            Status = NotificationStatus.Queued,
            TemplateId = templateId,
            IdempotencyKey = NormalizeOptional(idempotencyKey),
            Subject = NormalizeOptional(subject),
            Title = NormalizeOptional(title),
            Body = body,
            PayloadJson = NormalizeOptional(payloadJson),
            IsSecuritySensitive = isSecuritySensitive,
            ScheduledAt = scheduledAt,
            NextAttemptAt = scheduledAt
        };
    }

    public NotificationDeliveryAttempt StartDeliveryAttempt(string provider)
    {
        if (Status != NotificationStatus.Sending)
        {
            throw new InvalidOperationException("A notification must be sending before a delivery attempt starts.");
        }

        var attempt = NotificationDeliveryAttempt.Start(Id, _deliveryAttempts.Count + 1, provider);
        _deliveryAttempts.Add(attempt);
        Updated = DateTime.UtcNow;
        return attempt;
    }

    public void StartSending()
    {
        if (Status != NotificationStatus.Queued)
        {
            throw new InvalidOperationException($"A notification in status '{Status}' cannot start sending.");
        }

        if (NextAttemptAt > DateTime.UtcNow)
        {
            throw new InvalidOperationException("The notification is not ready for its next attempt.");
        }

        Status = NotificationStatus.Sending;
        NextAttemptAt = null;
        Updated = DateTime.UtcNow;
    }

    public void MarkSent(string? providerMessageId = null)
    {
        EnsureSending();
        Status = NotificationStatus.Sent;
        ProviderMessageId = NormalizeOptional(providerMessageId);
        SentAt = DateTime.UtcNow;
        FailureReason = null;
        Updated = SentAt;
    }

    public void MarkDelivered()
    {
        if (Status != NotificationStatus.Sent)
        {
            throw new InvalidOperationException($"A notification in status '{Status}' cannot be marked delivered.");
        }

        Status = NotificationStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;
        Updated = DeliveredAt;
    }

    public void MarkFailed(string reason, DateTime? retryAt = null)
    {
        EnsureSending();
        RequireText(reason, nameof(reason));
        EnsureUtc(retryAt, nameof(retryAt));

        RetryCount++;
        FailureReason = reason.Trim();
        NextAttemptAt = retryAt;
        Status = retryAt.HasValue ? NotificationStatus.Queued : NotificationStatus.Failed;
        Updated = DateTime.UtcNow;
    }

    public void MarkSkipped(string reason)
    {
        if (Status != NotificationStatus.Queued)
        {
            throw new InvalidOperationException($"A notification in status '{Status}' cannot be skipped.");
        }

        RequireText(reason, nameof(reason));
        FailureReason = reason.Trim();
        Status = NotificationStatus.Skipped;
        NextAttemptAt = null;
        Updated = DateTime.UtcNow;
    }

    private void EnsureSending()
    {
        if (Status != NotificationStatus.Sending)
        {
            throw new InvalidOperationException($"A notification in status '{Status}' cannot complete a delivery attempt.");
        }
    }

    private static void RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A value is required.", parameterName);
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void EnsureUtc(DateTime? value, string parameterName)
    {
        if (value.HasValue && value.Value.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The timestamp must be UTC.", parameterName);
        }
    }
}
