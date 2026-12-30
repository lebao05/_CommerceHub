using Content.Application.Abstractions;
using Content.Domain;
using MediatR;

namespace Content.Application.Queries;

public sealed class ListCampaignsQueryHandler(ICampaignRepository campaigns)
    : IRequestHandler<ListCampaignsQuery, IReadOnlyList<Campaign>>
{
    public async Task<IReadOnlyList<Campaign>> Handle(ListCampaignsQuery request, CancellationToken token)
    {
        var items = await campaigns.ListAsync(token);
        return request.ActiveOnly
            ? items.Where(campaign => campaign.IsActiveAt(DateTime.UtcNow))
                .OrderBy(campaign => campaign.SortOrder).ThenBy(campaign => campaign.Id).ToArray()
            : items;
    }
}

