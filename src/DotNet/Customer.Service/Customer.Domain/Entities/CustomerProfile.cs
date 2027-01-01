namespace Customer.Domain;

public sealed class CustomerProfile
{
    private CustomerProfile() { }

    public CustomerProfile(string identityUserId, string? fullName = null)
    {
        IdentityUserId = identityUserId;
        FullName = fullName?.Trim() ?? string.Empty;
        CreatedAt = UpdatedAt = DateTime.UtcNow;
        NotificationsEnabled = true;
    }

    public string IdentityUserId { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string? Phone { get; private set; }
    public string? Gender { get; private set; }
    public DateOnly? DateOfBirth { get; private set; }
    public bool NotificationsEnabled { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public void Update(string fullName, string? phone, string? gender, DateOnly? dateOfBirth)
    {
        FullName = fullName.Trim();
        Phone = EmptyToNull(phone);
        Gender = EmptyToNull(gender);
        DateOfBirth = dateOfBirth;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetNotificationsEnabled(bool enabled)
    {
        NotificationsEnabled = enabled;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsValid() => !string.IsNullOrWhiteSpace(FullName) && FullName.Trim().Length <= 120 &&
        (Phone is null || Phone.Length <= 32) && (Gender is null or "" or "male" or "female" or "other") &&
        (DateOfBirth is null || DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow));

    private static string? EmptyToNull(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
