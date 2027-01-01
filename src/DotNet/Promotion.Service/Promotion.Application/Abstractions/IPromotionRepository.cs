using Promotion.Domain.Entities;
using PromotionEntity = global::Promotion.Domain.Entities.Promotion;
using Promotion.Domain;
using Promotion.Application;

namespace Promotion.Application.Abstractions;

public interface IPromotionRepository
{
    Task<IReadOnlyList<PromotionEntity>> ListAsync(CancellationToken token);
    Task CreateAsync(PromotionEntity rule, CancellationToken token);
    Task<bool> UpdateAsync(PromotionEntity rule, CancellationToken token);
    Task<bool> SetActiveAsync(Guid id, bool active, CancellationToken token);
    Task<PromotionReservation?> ReserveAsync(ReservePromotionRequest request, CancellationToken token);
    Task StageRejectionAsync(Guid orderId, CancellationToken token);
    Task StageNotAppliedAsync(Guid orderId, CancellationToken token);
    Task SettleReservationAsync(Guid orderId, string status, CancellationToken token);
}


