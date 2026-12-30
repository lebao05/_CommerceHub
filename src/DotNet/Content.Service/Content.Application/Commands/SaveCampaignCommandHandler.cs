using Content.Application.Abstractions;
using Content.Domain;
using MediatR;

namespace Content.Application.Commands;

public sealed class SaveCampaignCommandHandler(ICampaignRepository campaigns)
    : IRequestHandler<SaveCampaignCommand, bool>
{
    public Task<bool> Handle(SaveCampaignCommand request, CancellationToken token) =>
        request.Campaign.IsValid()
            ? campaigns.SaveAsync(request.Campaign, request.Update, token)
            : Task.FromResult(false);
}

