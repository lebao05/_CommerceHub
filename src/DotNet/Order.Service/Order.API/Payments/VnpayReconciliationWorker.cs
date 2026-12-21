using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions;
using Order.Domain.Enums;
using Order.Infrastructure.Persistence;

namespace Order.API.Payments;

// Reconcile abandoned checkout sessions with the gateway before releasing stock.
public sealed class VnpayReconciliationWorker(IServiceScopeFactory scopes, IHttpClientFactory clients,
    ILogger<VnpayReconciliationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var gateway = scope.ServiceProvider.GetRequiredService<VnpayGateway>();
                if (gateway.Configured)
                {
                    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
                    var cutoff = DateTime.UtcNow.AddMinutes(-20);
                    var ids = await db.Orders.AsNoTracking().Where(o => o.OrderStatus == OrderStatus.AwaitingPayment &&
                        o.Payment != null && o.Payment.Created < cutoff).Select(o => o.Id).Take(50).ToListAsync(stoppingToken);
                    foreach (var id in ids)
                    {
                        try { await ReconcileAsync(id, stoppingToken); }
                        catch (Exception e) when (!stoppingToken.IsCancellationRequested)
                        { logger.LogError(e, "VNPay reconciliation failed for order {OrderId}", id); }
                    }
                }
            }
            catch (Exception e) when (!stoppingToken.IsCancellationRequested)
            { logger.LogError(e, "VNPay reconciliation scan failed"); }
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task ReconcileAsync(Guid id, CancellationToken token)
    {
        using var scope = scopes.CreateScope();
        var orders = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
        var order = await orders.FindByIdAsync(id, token);
        if (order?.OrderStatus != OrderStatus.AwaitingPayment) return;
        var gateway = scope.ServiceProvider.GetRequiredService<VnpayGateway>();
        var processor = scope.ServiceProvider.GetRequiredService<VnpayPaymentProcessor>();
        using var http = clients.CreateClient("VnpayQuery");
        var result = await gateway.QueryAsync(order, http, token);
        if (result.State == "Paid" && result.TransactionNo is not null)
            await processor.ProcessAsync(id, order.Payment!.Amount * 100, true, result.TransactionNo, token);
        else if (result.State == "NotFound")
            await processor.ProcessAsync(id, order.Payment!.Amount * 100, false, "VNPay payment window expired.", token);
        else logger.LogWarning("VNPay result requires reconciliation for order {OrderId}", id);
    }
}
