using BuildingBlocks.Core.Domain;
using Notification.Domain.Enums;

namespace Notification.Domain.Entities;

public class NotificationTemplate : EntityBase
{
    public string Key { get; private set; } = string.Empty;
    public NotificationChannel Channel { get; private set; }
    public string Locale { get; private set; } = "en";
    public int Version { get; private set; }
    public string? Subject { get; private set; }
    public string? Title { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    private NotificationTemplate() { }

    public static NotificationTemplate Create(
        string key,
        NotificationChannel channel,
        string body,
        string locale = "en",
        int version = 1,
        string? subject = null,
        string? title = null)
    {
        RequireText(key, nameof(key));
        RequireText(body, nameof(body));
        RequireText(locale, nameof(locale));
        if (!Enum.IsDefined(channel))
        {
            throw new ArgumentOutOfRangeException(nameof(channel));
        }

        if (version <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(version), "Version must be positive.");
        }

        return new NotificationTemplate
        {
            Key = key.Trim(),
            Channel = channel,
            Locale = locale.Trim(),
            Version = version,
            Subject = NormalizeOptional(subject),
            Title = NormalizeOptional(title),
            Body = body,
            IsActive = true
        };
    }

    public void UpdateContent(string body, string? subject = null, string? title = null)
    {
        RequireText(body, nameof(body));
        Body = body;
        Subject = NormalizeOptional(subject);
        Title = NormalizeOptional(title);
        Updated = DateTime.UtcNow;
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
        Updated = DateTime.UtcNow;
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
}
