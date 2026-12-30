using Content.Application.Abstractions;
using Content.Domain;
using MediatR;

namespace Content.Application.Commands;

public sealed class DeleteCampaignCommandHandler(ICampaignRepository campaigns)
    : IRequestHandler<DeleteCampaignCommand, bool>
{
    public Task<bool> Handle(DeleteCampaignCommand request, CancellationToken token) =>
        campaigns.DeleteAsync(request.Id, token);
}

