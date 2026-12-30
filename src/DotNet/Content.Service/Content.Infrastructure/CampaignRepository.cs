using Content.Application.Abstractions;
using Content.Domain;
using Content.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Content.Infrastructure;

public sealed class CampaignRepository(ContentDbContext db) : ICampaignRepository
{
    public async Task<IReadOnlyList<Campaign>> ListAsync(CancellationToken token) =>
        await db.Campaigns.AsNoTracking().ToListAsync(token);

    public async Task<bool> SaveAsync(Campaign campaign, bool update, CancellationToken token)
    {
        if (update)
        {
            var current = await db.Campaigns.FindAsync([campaign.Id], token);
            if (current is null) return false;
            db.Entry(current).CurrentValues.SetValues(campaign);
        }
        else db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(token);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken token)
    {
        var campaign = await db.Campaigns.FindAsync([id], token);
        if (campaign is null) return false;
        db.Campaigns.Remove(campaign);
        await db.SaveChangesAsync(token);
        return true;
    }
}

