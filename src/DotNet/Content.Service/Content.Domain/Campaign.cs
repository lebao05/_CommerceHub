namespace Content.Domain;

public sealed record Campaign(Guid Id, string Kind, string Title, string Description,
    string? ImageUrl, string? LinkUrl, string? LinkLabel, DateTime StartsAt, DateTime EndsAt,
    bool Enabled, int SortOrder)
{
    public bool IsActiveAt(DateTime instant) => Enabled && StartsAt <= instant && instant < EndsAt;

    public bool IsValid() => !string.IsNullOrWhiteSpace(Title) && Title.Length <= 160 &&
        Kind is "banner" or "popup" && StartsAt.Kind == DateTimeKind.Utc &&
        EndsAt.Kind == DateTimeKind.Utc && EndsAt > StartsAt &&
        SafeUrl(ImageUrl) && SafeUrl(LinkUrl) && (Description?.Length ?? 0) <= 2000;

    private static bool SafeUrl(string? value) => string.IsNullOrEmpty(value) ||
        (value.StartsWith('/') && !value.StartsWith("//") && !value.Contains('\\')) ||
        (Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps);
}
