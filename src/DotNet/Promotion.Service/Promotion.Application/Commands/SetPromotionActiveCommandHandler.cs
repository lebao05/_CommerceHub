using Promotion.Application.Abstractions;
using MediatR;

namespace Promotion.Application.Commands;

public sealed class SetPromotionActiveCommandHandler(IPromotionRepository promotions)
    : IRequestHandler<SetPromotionActiveCommand, bool>
{
    public Task<bool> Handle(SetPromotionActiveCommand request, CancellationToken token) =>
        promotions.SetActiveAsync(request.Id, request.Active, token);
}

