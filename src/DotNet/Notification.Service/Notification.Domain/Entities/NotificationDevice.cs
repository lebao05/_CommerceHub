using BuildingBlocks.Core.Domain;

namespace Notification.Domain.Entities;

public class NotificationDevice : EntityBase
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public string Provider { get; private set; } = string.Empty;
    public string Platform { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime? LastSeenAt { get; private set; }

    private NotificationDevice() { }

    public static NotificationDevice Register(Guid userId, string token, string provider, string platform)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A user is required.", nameof(userId));
        }

        RequireText(token, nameof(token));
        RequireText(provider, nameof(provider));
        RequireText(platform, nameof(platform));

        return new NotificationDevice
        {
            UserId = userId,
            Token = token.Trim(),
            Provider = provider.Trim(),
            Platform = platform.Trim(),
            IsActive = true,
            LastSeenAt = DateTime.UtcNow
        };
    }

    public void RecordSeen()
    {
        LastSeenAt = DateTime.UtcNow;
        Updated = LastSeenAt;
    }

    public void Deactivate()
    {
        IsActive = false;
        Updated = DateTime.UtcNow;
    }

    private static void RequireText(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("A value is required.", parameterName);
        }
    }
}
