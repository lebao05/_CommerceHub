using Promotion.Domain.Entities;
using Promotion.Application.Abstractions;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Commands;

public sealed class UpdatePromotionCommandHandler(IPromotionRepository promotions)
    : IRequestHandler<UpdatePromotionCommand, bool>
{
    public Task<bool> Handle(UpdatePromotionCommand request, CancellationToken token) =>
        PromotionRules.IsValid(request.Rule) ? promotions.UpdateAsync(request.Rule, token) : Task.FromResult(false);
}


