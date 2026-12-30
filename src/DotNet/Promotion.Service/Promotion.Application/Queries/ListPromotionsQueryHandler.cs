using Promotion.Domain.Entities;
using Promotion.Application.Abstractions;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Queries;

public sealed class ListPromotionsQueryHandler(IPromotionRepository promotions)
    : IRequestHandler<ListPromotionsQuery, IReadOnlyList<PromotionRule>>
{
    public Task<IReadOnlyList<PromotionRule>> Handle(ListPromotionsQuery request, CancellationToken token) =>
        promotions.ListAsync(token);
}


