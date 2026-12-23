using BuildingBlocks.Application.EventBus.Events;
using Promotion.Domain.Events;

namespace Promotion.Application.Abstractions;

public interface IPromotionOrderSessionFactory
{
    Task<IPromotionOrderSession> BeginAsync(Guid orderId, CancellationToken cancellationToken);
}

public interface IPromotionOrderSession : IAsyncDisposable
{
    Task<bool> HasDecisionOrSettlementAsync(Guid orderId, CancellationToken cancellationToken);
    Task<PromotionReservation?> ReserveAsync(ReservePromotionRequest request, CancellationToken cancellationToken);
    Task SaveDecisionAsync(Guid orderId, IntegrationEvent decision,
        PromotionDecisionRecordedDomainEvent domainEvent, CancellationToken cancellationToken);
    Task<string?> GetSettlementAsync(Guid orderId, CancellationToken cancellationToken);
    Task SettleReservationAsync(Guid orderId, string status, CancellationToken cancellationToken);
    Task CommitAsync(CancellationToken cancellationToken);
}
