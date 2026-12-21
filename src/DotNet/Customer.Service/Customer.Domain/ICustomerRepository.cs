namespace Customer.Domain;

public sealed record CustomerProfileData(string FullName, string? Phone, string? Gender, DateOnly? DateOfBirth);

public sealed record CustomerAddressData(string Label, string RecipientName, string Phone, string Street,
    string City, string? Province, bool IsDefault);

public interface ICustomerRepository
{
    Task<CustomerProfile> GetProfileAsync(string identityUserId, string? initialName, CancellationToken token);
    Task<CustomerProfile> UpdateProfileAsync(string identityUserId, string? initialName, CustomerProfileData data, CancellationToken token);
    Task<IReadOnlyList<CustomerAddress>> ListAddressesAsync(string identityUserId, CancellationToken token);
    Task<CustomerAddress?> SaveAddressAsync(string identityUserId, string? initialName, Guid? id, CustomerAddressData data, CancellationToken token);
    Task<bool> SetDefaultAddressAsync(string identityUserId, Guid id, CancellationToken token);
    Task<bool> DeleteAddressAsync(string identityUserId, Guid id, CancellationToken token);
    Task<CustomerNotificationSettings> GetNotificationSettingsAsync(string identityUserId, string? initialName, CancellationToken token);
    Task<CustomerNotificationSettings> UpdateNotificationSettingsAsync(string identityUserId, string? initialName, bool enabled, CancellationToken token);
}

public sealed record CustomerNotificationSettings(bool NotificationsEnabled);
