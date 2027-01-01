using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.Outbox;
using Merchandise.Application.IntegrationEvents;
using Merchandise.Domain.Entities;
using Merchandise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Merchandise.Infrastructure.Eventing;

public sealed class CheckOrderStockHandler
    : IIntegrationEventHandler<OrderStatusChangedToAwaitingValidationIntegrationEvent>
{
    private readonly MerchandiseDbContext _db;
    public CheckOrderStockHandler(MerchandiseDbContext db) => _db = db;

    public async Task Handle(OrderStatusChangedToAwaitingValidationIntegrationEvent message)
    {
        var strategy = _db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await _db.Database.BeginTransactionAsync();
            // Serialize duplicate deliveries for the same order.
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({message.OrderId.ToString()}, 0))");
            if (await _db.Set<StockDecision>().AnyAsync(x => x.OrderId == message.OrderId))
            {
                await tx.CommitAsync();
                return;
            }

            var lines = message.Items.GroupBy(x => x.VariantId)
                .Select(g => (VariantId: g.Key, Quantity: g.Sum(x => x.Quantity)))
                .OrderBy(x => x.VariantId).ToArray();
            var stocks = new List<(StockItem Stock, decimal Quantity)>();
            string? reason = lines.Length == 0 || message.Items.Any(x =>
                x.VariantId == Guid.Empty || x.Quantity <= 0) ? "Invalid order lines." : null;

            if (reason is null)
            {
                foreach (var line in lines)
                {
                    // Lock in a consistent order to prevent overselling and deadlocks.
                    var stock = await _db.StockItems.FromSqlInterpolated(
                        $"SELECT * FROM stock_items WHERE variant_id = {line.VariantId} FOR UPDATE")
                        .SingleOrDefaultAsync();
                    if (stock is null || stock.Available < line.Quantity)
                    {
                        reason = "Insufficient stock.";
                        break;
                    }
                    stocks.Add((stock, line.Quantity));
                }
            }

            if (reason is null)
            {
                var reservation = Reservation.Create(message.OrderId, DateTime.UtcNow.AddMinutes(30));
                foreach (var (stock, quantity) in stocks)
                {
                    stock.Reserve(quantity, "order-service");
                    reservation.AddLine(stock.VariantId, quantity);
                }
                reservation.Activate();
                _db.Reservations.Add(reservation);
            }

            var confirmed = reason is null;
            _db.Set<StockDecision>().Add(new StockDecision(message.OrderId, confirmed, reason));
            _db.OutboxMessages.Add(OutboxMessage.FromDomainEvent(
                new StockCheckedDomainEvent(message.OrderId, confirmed, reason)));
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        });
    }
}
