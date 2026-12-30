using Promotion.Domain.Entities;
using Promotion.Domain;

namespace Promotion.Application.Abstractions;

public interface IPromotionRepository
{
    Task<IReadOnlyList<PromotionRule>> ListAsync(CancellationToken token);
    Task CreateAsync(PromotionRule rule, CancellationToken token);
    Task<bool> UpdateAsync(PromotionRule rule, CancellationToken token);
    Task<bool> SetActiveAsync(Guid id, bool active, CancellationToken token);
}


