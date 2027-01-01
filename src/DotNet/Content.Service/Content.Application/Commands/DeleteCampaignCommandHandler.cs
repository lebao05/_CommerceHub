using Content.Application.Abstractions;
using Content.Domain;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;
using MediatR;

namespace Content.Application.Commands;

public sealed class DeleteCampaignCommandHandler(ICampaignRepository campaigns, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCampaignCommand, Result>
{
    public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken token)
    {
        if (!await campaigns.DeleteAsync(request.Id, token)) return Result.Failure(ContentErrors.CampaignNotFound);
        await unitOfWork.SaveChangesAsync(token);
        return Result.Success();
    }
}

