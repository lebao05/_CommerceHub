using BuildingBlocks.Core.Domain;

namespace Content.Domain;

public sealed class Campaign : EntityBase
{
    private Campaign() { }

    public Campaign(Guid id, string kind, string title, string description,
        string? imageUrl, string? linkUrl, string? linkLabel, DateTime startsAt, DateTime endsAt,
        bool enabled, int sortOrder)
    {
        Id = id;
        Kind = kind;
        Title = title;
        Description = description;
        ImageUrl = imageUrl;
        LinkUrl = linkUrl;
        LinkLabel = linkLabel;
        StartsAt = startsAt;
        EndsAt = endsAt;
        Enabled = enabled;
        SortOrder = sortOrder;
    }

    public string Kind { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string? ImageUrl { get; private set; }
    public string? LinkUrl { get; private set; }
    public string? LinkLabel { get; private set; }
    public DateTime StartsAt { get; private set; }
    public DateTime EndsAt { get; private set; }
    public bool Enabled { get; private set; }
    public int SortOrder { get; private set; }

    public bool IsActiveAt(DateTime instant) => Enabled && StartsAt <= instant && instant < EndsAt;

    public bool IsValid() => !string.IsNullOrWhiteSpace(Title) && Title.Length <= 160 &&
        Kind is "banner" or "popup" && StartsAt.Kind == DateTimeKind.Utc &&
        EndsAt.Kind == DateTimeKind.Utc && EndsAt > StartsAt &&
        SafeUrl(ImageUrl) && SafeUrl(LinkUrl) && (Description?.Length ?? 0) <= 2000;

    private static bool SafeUrl(string? value) => string.IsNullOrEmpty(value) ||
        (value.StartsWith('/') && !value.StartsWith("//") && !value.Contains('\\')) ||
        (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);
}
