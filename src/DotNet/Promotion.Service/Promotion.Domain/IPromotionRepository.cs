namespace Promotion.Domain;

public interface IPromotionRepository
{
    Task<IReadOnlyList<PromotionRule>> ListAsync(CancellationToken token);
    Task CreateAsync(PromotionRule rule, CancellationToken token);
    Task<bool> UpdateAsync(PromotionRule rule, CancellationToken token);
    Task<bool> SetActiveAsync(Guid id, bool active, CancellationToken token);
}
