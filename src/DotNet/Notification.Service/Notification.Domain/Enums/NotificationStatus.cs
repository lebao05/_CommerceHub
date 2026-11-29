namespace Notification.Domain.Enums;

public enum NotificationStatus
{
    Queued,
    Sending,
    Sent,
    Delivered,
    Failed,
    Skipped
}
