using BuildingBlocks.Application.EventBus.Abstractions;
using Merchandise.Application.IntegrationEvents;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Enums;
using Merchandise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Merchandise.Infrastructure.Eventing;

public sealed class SettleOrderStockHandler(MerchandiseDbContext db)
    : IIntegrationEventHandler<OrderStatusChangedIntegrationEvent>
{
    public async Task Handle(OrderStatusChangedIntegrationEvent message)
    {
        if (message.Status is not ("Confirmed" or "Cancelled")) return;
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({message.OrderId.ToString()}, 0))");
            var reservation = await db.Reservations.Include(r => r.Lines)
                .SingleOrDefaultAsync(r => r.OrderId == message.OrderId);
            if (reservation is null && message.Status == "Cancelled" &&
                !await db.Set<StockDecision>().AnyAsync(d => d.OrderId == message.OrderId))
                db.Set<StockDecision>().Add(new StockDecision(message.OrderId, false, "Order cancelled."));
            if (reservation?.Status == ReservationStatus.Active)
            {
                if (message.Status == "Confirmed") reservation.Commit();
                else
                {
                    foreach (var line in reservation.Lines.OrderBy(l => l.VariantId))
                    {
                        var stock = await db.StockItems.FromSqlInterpolated(
                            $"SELECT * FROM stock_items WHERE variant_id = {line.VariantId} FOR UPDATE").SingleAsync();
                        stock.Release(line.Quantity, "order-service");
                    }
                    reservation.Release(ReservationReleaseReason.Cancelled);
                }
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        });
    }
}
