using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Application.Abstractions;

/// <summary>
/// Persistence port for the order aggregate. The implementation lives in Order.Infrastructure and
/// wraps the order DbContext, whose SaveChanges writes the aggregate's domain events to the outbox
/// in the same transaction as the order rows.
/// </summary>
public interface IOrderRepository
{
    Task<OrderEntity?> FindByIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<OrderEntity?> FindByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default);

    Task AddAsync(OrderEntity order, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
