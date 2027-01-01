using Customer.Application.Abstractions;
using Customer.Domain;
using Microsoft.EntityFrameworkCore;

namespace Customer.Infrastructure.Persistence;

public sealed class CustomerRepository(CustomerDbContext db) : ICustomerRepository
{
    public Task<CustomerProfile> GetOrCreateProfileAsync(string identityUserId, string? initialName, CancellationToken token) =>
        GetOrCreateProfileCoreAsync(identityUserId, initialName, token);

    public async Task<CustomerProfile> UpdateProfileAsync(CustomerProfile profile, CancellationToken token)
    {
        var current = await db.Customers.FindAsync([profile.IdentityUserId], token);
        if (current is null)
        {
            db.Customers.Add(profile);
            return profile;
        }
        current.Update(profile.FullName, profile.Phone, profile.Gender, profile.DateOfBirth);
        return current;
    }

    public async Task<IReadOnlyList<CustomerAddress>> ListAddressesAsync(string identityUserId, CancellationToken token) =>
        await db.Addresses.AsNoTracking().Where(address => address.IdentityUserId == identityUserId)
            .OrderByDescending(address => address.IsDefault).ThenBy(address => address.CreatedAt).ThenBy(address => address.Id)
            .ToArrayAsync(token);

    public async Task<CustomerAddress?> SaveAddressAsync(CustomerAddress address, bool isNew,
        string? initialName, CancellationToken token)
    {
        var identityUserId = address.IdentityUserId;
        await GetOrCreateProfileCoreAsync(identityUserId, initialName, token);
        var defaults = address.IsDefault
            ? await db.Addresses.Where(item => item.IdentityUserId == identityUserId && item.IsDefault &&
                (isNew || item.Id != address.Id)).ToListAsync(token)
            : [];
        var current = isNew ? null : await db.Addresses.SingleOrDefaultAsync(
            item => item.Id == address.Id && item.IdentityUserId == identityUserId, token);
        if (!isNew && current is null) return null;

        var existingDefault = await db.Addresses.AnyAsync(item => item.IdentityUserId == identityUserId &&
            item.IsDefault && (isNew || item.Id != address.Id), token);
        var makeDefault = address.IsDefault || current?.IsDefault == true || !existingDefault;
        foreach (var defaultAddress in defaults) defaultAddress.SetDefault(false);

        if (current is null)
        {
            address.SetDefault(makeDefault);
            db.Addresses.Add(address);
            current = address;
        }
        else
        {
            current.Update(address.Label, address.RecipientName, address.Phone, address.Street,
                address.City, address.Province, address.IsDefault);
            current.SetDefault(makeDefault);
        }
        return current;
    }

    public async Task<bool> SetDefaultAddressAsync(string identityUserId, Guid id, CancellationToken token)
    {
        var defaults = await db.Addresses.Where(address => address.IdentityUserId == identityUserId &&
            address.IsDefault && address.Id != id).ToListAsync(token);
        var target = await db.Addresses.SingleOrDefaultAsync(address => address.IdentityUserId == identityUserId && address.Id == id, token);
        if (target is null) return false;
        foreach (var address in defaults) address.SetDefault(false);
        target.SetDefault(true);
        return true;
    }

    public async Task<bool> DeleteAddressAsync(string identityUserId, Guid id, CancellationToken token)
    {
        var address = await db.Addresses.SingleOrDefaultAsync(item => item.IdentityUserId == identityUserId && item.Id == id, token);
        if (address is null) return false;
        db.Addresses.Remove(address);
        if (address.IsDefault)
        {
            var replacement = await db.Addresses.Where(item => item.IdentityUserId == identityUserId && item.Id != id)
                .OrderBy(item => item.CreatedAt).ThenBy(item => item.Id).FirstOrDefaultAsync(token);
            replacement?.SetDefault(true);
        }
        return true;
    }

    public async Task<CustomerProfile> UpdateNotificationSettingsAsync(string identityUserId, string? initialName,
        bool enabled, CancellationToken token)
    {
        var profile = await GetOrCreateProfileCoreAsync(identityUserId, initialName, token);
        profile.SetNotificationsEnabled(enabled);
        return profile;
    }

    private async Task<CustomerProfile> GetOrCreateProfileCoreAsync(string identityUserId, string? initialName, CancellationToken token)
    {
        var profile = await db.Customers.FindAsync([identityUserId], token);
        if (profile is not null) return profile;
        profile = new CustomerProfile(identityUserId, initialName);
        db.Customers.Add(profile);
        return profile;
    }
}
