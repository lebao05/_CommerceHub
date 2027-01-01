using Promotion.Domain.Entities;
using Promotion.Application.Abstractions;
using MediatR;
using Promotion.Domain;
using BuildingBlocks.Core.Repositories;

namespace Promotion.Application.Commands;

public sealed class CreatePromotionCommandHandler(IPromotionRepository promotions, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePromotionCommand, bool>
{
    public async Task<bool> Handle(CreatePromotionCommand request, CancellationToken token)
    {
        if (!PromotionRules.IsValid(request.Rule)) return false;
        await promotions.CreateAsync(request.Rule, token);
        await unitOfWork.SaveChangesAsync(token);
        return true;
    }
}


