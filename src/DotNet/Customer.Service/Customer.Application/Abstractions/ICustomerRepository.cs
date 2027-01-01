using Customer.Domain;

namespace Customer.Application.Abstractions;

public interface ICustomerRepository
{
    Task<CustomerProfile> GetOrCreateProfileAsync(string identityUserId, string? initialName, CancellationToken token);
    Task<CustomerProfile> UpdateProfileAsync(CustomerProfile profile, CancellationToken token);
    Task<IReadOnlyList<CustomerAddress>> ListAddressesAsync(string identityUserId, CancellationToken token);
    Task<CustomerAddress?> SaveAddressAsync(CustomerAddress address, bool isNew, string? initialName, CancellationToken token);
    Task<bool> SetDefaultAddressAsync(string identityUserId, Guid id, CancellationToken token);
    Task<bool> DeleteAddressAsync(string identityUserId, Guid id, CancellationToken token);
    Task<CustomerProfile> UpdateNotificationSettingsAsync(string identityUserId, string? initialName, bool enabled, CancellationToken token);
}
