namespace Content.API.Contracts;

public sealed record UpdateCampaignRequest(
    string Kind,
    string Title,
    string Description,
    string? ImageUrl,
    string? LinkUrl,
    string? LinkLabel,
    DateTime StartsAt,
    DateTime EndsAt,
    bool Enabled,
    int SortOrder);
