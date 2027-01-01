using Promotion.Application.Abstractions;
using MediatR;
using BuildingBlocks.Core.Repositories;

namespace Promotion.Application.Commands;

public sealed class SetPromotionActiveCommandHandler(IPromotionRepository promotions, IUnitOfWork unitOfWork)
    : IRequestHandler<SetPromotionActiveCommand, bool>
{
    public async Task<bool> Handle(SetPromotionActiveCommand request, CancellationToken token)
    {
        if (!await promotions.SetActiveAsync(request.Id, request.Active, token)) return false;
        await unitOfWork.SaveChangesAsync(token);
        return true;
    }
}

