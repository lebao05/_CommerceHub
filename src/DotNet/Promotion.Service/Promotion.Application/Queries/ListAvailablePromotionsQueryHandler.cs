using Promotion.Application.Abstractions;
using MediatR;
using Promotion.Domain;

namespace Promotion.Application.Queries;

public sealed class ListAvailablePromotionsQueryHandler(IPromotionRepository promotions)
    : IRequestHandler<ListAvailablePromotionsQuery, IReadOnlyList<AvailablePromotion>>
{
    public async Task<IReadOnlyList<AvailablePromotion>> Handle(ListAvailablePromotionsQuery request, CancellationToken token)
    {
        var now = DateTime.UtcNow;
        return (await promotions.ListAsync(token))
            .Where(rule => rule.Active && rule.Type == "coupon" && rule.StartAt <= now && rule.EndAt > now && rule.Code is not null)
            .Select(rule => new AvailablePromotion(rule.Id, rule.Name, rule.Code!, rule.DiscountType,
                rule.DiscountValue, rule.MinimumOrderAmount, rule.MaximumDiscountAmount, rule.StartAt,
                rule.EndAt, rule.CategoryIds, rule.ProductIds ?? [])).ToArray();
    }
}

