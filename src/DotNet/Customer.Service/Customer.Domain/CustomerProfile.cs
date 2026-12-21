namespace Customer.Domain;

public sealed record CustomerProfile(
    string IdentityUserId,
    string FullName,
    string? Phone,
    string? Gender,
    DateOnly? DateOfBirth,
    bool NotificationsEnabled,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public sealed record CustomerAddress(
    Guid Id,
    string Label,
    string RecipientName,
    string Phone,
    string Street,
    string City,
    string? Province,
    bool IsDefault,
    DateTime CreatedAt,
    DateTime UpdatedAt);
