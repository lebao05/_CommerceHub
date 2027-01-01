using Content.Application.Abstractions;
using Content.Domain;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using MediatR;

namespace Content.Application.Commands;

public sealed class SaveCampaignCommandHandler(ICampaignRepository campaigns, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCampaignCommand, Result>
{
    public async Task<Result> Handle(SaveCampaignCommand request, CancellationToken token)
    {
        if (!request.Campaign.IsValid()) return Result.Failure(ContentErrors.InvalidCampaign);
        if (!await campaigns.SaveAsync(request.Campaign, request.Update, token))
            return Result.Failure(ContentErrors.CampaignNotFound);

        await unitOfWork.SaveChangesAsync(token);
        return Result.Success();
    }
}

