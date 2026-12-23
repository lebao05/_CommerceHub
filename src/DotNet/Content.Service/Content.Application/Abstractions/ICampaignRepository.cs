using Content.Domain;

namespace Content.Application.Abstractions;

public interface ICampaignRepository
{
    Task<IReadOnlyList<Campaign>> ListAsync(CancellationToken token);
    Task<bool> SaveAsync(Campaign campaign, bool update, CancellationToken token);
    Task<bool> DeleteAsync(Guid id, CancellationToken token);
}

