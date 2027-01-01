using Promotion.Domain.Entities;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;
using Promotion.Application.Abstractions;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Queries;

public sealed class ListPromotionsQueryHandler(IPromotionRepository promotions)
    : IRequestHandler<ListPromotionsQuery, IReadOnlyList<PromotionEntity>>
{
    public Task<IReadOnlyList<PromotionEntity>> Handle(ListPromotionsQuery request, CancellationToken token) =>
        promotions.ListAsync(token);
}


