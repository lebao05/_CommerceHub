namespace Customer.API;

public sealed record CustomerProfile(
    string IdentityUserId,
    string FullName,
    string? Phone,
    string? Gender,
    DateOnly? DateOfBirth,
    bool NotificationsEnabled,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public sealed record UpdateCustomerProfileRequest(
    string? FullName,
    string? Phone,
    string? Gender,
    DateOnly? DateOfBirth);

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

public sealed record SaveCustomerAddressRequest(
    string Label,
    string RecipientName,
    string Phone,
    string Street,
    string City,
    string? Province,
    bool IsDefault);

public sealed record CustomerNotificationSettings(bool NotificationsEnabled);
