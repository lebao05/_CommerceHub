using Content.Domain;
using MediatR;

namespace Content.Application;

public sealed record ListCampaignsQuery(bool ActiveOnly) : IRequest<IReadOnlyList<Campaign>>;
public sealed record SaveCampaignCommand(Campaign Campaign, bool Update) : IRequest<bool>;
public sealed record DeleteCampaignCommand(Guid Id) : IRequest<bool>;

public sealed class CampaignRequestHandler(ICampaignRepository campaigns) :
    IRequestHandler<ListCampaignsQuery, IReadOnlyList<Campaign>>,
    IRequestHandler<SaveCampaignCommand, bool>,
    IRequestHandler<DeleteCampaignCommand, bool>
{
    public Task<IReadOnlyList<Campaign>> Handle(ListCampaignsQuery request, CancellationToken token) =>
        ListAsync(request.ActiveOnly, token);

    public async Task<bool> Handle(SaveCampaignCommand request, CancellationToken token) =>
        request.Campaign.IsValid() && await campaigns.SaveAsync(request.Campaign, request.Update, token);

    public Task<bool> Handle(DeleteCampaignCommand request, CancellationToken token) =>
        campaigns.DeleteAsync(request.Id, token);

    private async Task<IReadOnlyList<Campaign>> ListAsync(bool activeOnly, CancellationToken token)
    {
        var items = await campaigns.ListAsync(token);
        return activeOnly ? items.Where(campaign => campaign.IsActiveAt(DateTime.UtcNow))
            .OrderBy(campaign => campaign.SortOrder).ThenBy(campaign => campaign.Id).ToArray() : items;
    }
}
