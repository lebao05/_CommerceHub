using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions;
using Order.Infrastructure.Persistence;
using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly OrderDbContext _dbContext;

    public OrderRepository(OrderDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<OrderEntity?> FindByIdAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        _dbContext.Orders
            .Include(order => order.Items)
            .Include(order => order.Payment)
            .Include(order => order.Shipments)
            .SingleOrDefaultAsync(order => order.Id == orderId, cancellationToken);

    public Task<OrderEntity?> FindByIdempotencyKeyAsync(
        string idempotencyKey,
        CancellationToken cancellationToken = default) =>
        _dbContext.Orders
            .Include(order => order.Items)
            .Include(order => order.Payment)
            .Include(order => order.Shipments)
            .FirstOrDefaultAsync(order => order.IdempotencyKey == idempotencyKey, cancellationToken);

    public async Task AddAsync(OrderEntity order, CancellationToken cancellationToken = default) =>
        await _dbContext.Orders.AddAsync(order, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}
