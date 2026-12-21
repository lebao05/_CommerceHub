using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions;
using Order.Domain.Enums;
using Order.Infrastructure.Persistence;

namespace Order.API.Payments;

public sealed class VnpayPaymentProcessor(OrderDbContext db, IOrderRepository orders)
{
    // Serialize IPN and reconciliation for the same order, including promotion settlement.
    public async Task<string> ProcessAsync(Guid id, decimal? amount, bool paid, string value, CancellationToken token)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(token);
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({id.ToString()}, 1))", token);
            var order = await orders.FindByIdAsync(id, token);
            if (order?.Payment is null || order.Payment.Provider != PaymentProvider.Vnpay) return "NotFound";
            if (amount is decimal expected && expected != order.Payment.Amount * 100) return "InvalidAmount";
            if (order.OrderStatus != OrderStatus.AwaitingPayment)
                return paid && order.Payment.Status != PaymentStatus.Captured ? "Reconcile" : "Closed";
            if (paid)
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 128) return "Reconcile";
                order.CompletePayment(value);
            }
            else order.FailPayment(value);
            await orders.SaveChangesAsync(token);
            await tx.CommitAsync(token);
            return "Processed";
        });
    }
}
