using MediatR;
using Promotion.Domain;

namespace Promotion.Application;

public sealed record ListPromotionsQuery : IRequest<IReadOnlyList<PromotionRule>>;
public sealed record ListAvailablePromotionsQuery : IRequest<IReadOnlyList<AvailablePromotion>>;
public sealed record CreatePromotionCommand(PromotionRule Rule) : IRequest<bool>;
public sealed record UpdatePromotionCommand(PromotionRule Rule) : IRequest<bool>;
public sealed record SetPromotionActiveCommand(Guid Id, bool Active) : IRequest<bool>;

public sealed class PromotionCodeConflictException() : Exception("Coupon code already exists.");

public sealed class PromotionRequestHandler(IPromotionRepository promotions) :
    IRequestHandler<ListPromotionsQuery, IReadOnlyList<PromotionRule>>,
    IRequestHandler<ListAvailablePromotionsQuery, IReadOnlyList<AvailablePromotion>>,
    IRequestHandler<CreatePromotionCommand, bool>,
    IRequestHandler<UpdatePromotionCommand, bool>,
    IRequestHandler<SetPromotionActiveCommand, bool>
{
    public Task<IReadOnlyList<PromotionRule>> Handle(ListPromotionsQuery request, CancellationToken token) =>
        promotions.ListAsync(token);

    public async Task<IReadOnlyList<AvailablePromotion>> Handle(ListAvailablePromotionsQuery request, CancellationToken token)
    {
        var now = DateTime.UtcNow;
        return (await promotions.ListAsync(token))
            .Where(rule => rule.Active && rule.Type == "coupon" && rule.StartAt <= now && rule.EndAt > now && rule.Code is not null)
            .Select(rule => new AvailablePromotion(rule.Id, rule.Name, rule.Code!, rule.DiscountType,
                rule.DiscountValue, rule.MinimumOrderAmount, rule.MaximumDiscountAmount, rule.StartAt,
                rule.EndAt, rule.CategoryIds, rule.ProductIds ?? []))
            .ToArray();
    }

    public async Task<bool> Handle(CreatePromotionCommand request, CancellationToken token)
    {
        if (!PromotionRules.IsValid(request.Rule)) return false;
        await promotions.CreateAsync(request.Rule, token);
        return true;
    }

    public Task<bool> Handle(UpdatePromotionCommand request, CancellationToken token) =>
        PromotionRules.IsValid(request.Rule) ? promotions.UpdateAsync(request.Rule, token) : Task.FromResult(false);

    public Task<bool> Handle(SetPromotionActiveCommand request, CancellationToken token) =>
        promotions.SetActiveAsync(request.Id, request.Active, token);
}
