using Promotion.Domain.Entities;
using Promotion.Application.Abstractions;
using MediatR;
using Promotion.Domain;
using BuildingBlocks.Core.Repositories;

namespace Promotion.Application.Commands;

public sealed class UpdatePromotionCommandHandler(IPromotionRepository promotions, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePromotionCommand, bool>
{
    public async Task<bool> Handle(UpdatePromotionCommand request, CancellationToken token)
    {
        if (!PromotionRules.IsValid(request.Rule)) return false;
        if (!await promotions.UpdateAsync(request.Rule, token)) return false;
        await unitOfWork.SaveChangesAsync(token);
        return true;
    }
}


