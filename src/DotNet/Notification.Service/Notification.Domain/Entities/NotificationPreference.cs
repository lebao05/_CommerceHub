using BuildingBlocks.Core.Domain;
using Notification.Domain.Enums;

namespace Notification.Domain.Entities;

public class NotificationPreference : EntityBase
{
    public Guid UserId { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public string Category { get; private set; } = string.Empty;
    public bool IsEnabled { get; private set; }

    private NotificationPreference() { }

    public static NotificationPreference Create(
        Guid userId,
        NotificationChannel channel,
        string category,
        bool isEnabled)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A user is required.", nameof(userId));
        }

        if (!Enum.IsDefined(channel))
        {
            throw new ArgumentOutOfRangeException(nameof(channel));
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ArgumentException("A category is required.", nameof(category));
        }

        return new NotificationPreference
        {
            UserId = userId,
            Channel = channel,
            Category = category.Trim(),
            IsEnabled = isEnabled
        };
    }

    public void SetEnabled(bool isEnabled)
    {
        IsEnabled = isEnabled;
        Updated = DateTime.UtcNow;
    }
}
