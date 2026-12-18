using System.Text.Json;
using BuildingBlocks.Application.EventBus.Events;
using Npgsql;
using NpgsqlTypes;
using Promotion.Application;

namespace Promotion.Infrastructure;

public sealed class PromotionWorkflow(NpgsqlDataSource source, PromotionStore store)
{
    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task SubmittedAsync(OrderStatusChangedToSubmittedIntegrationEvent message, CancellationToken token)
    {
        await using var connection = await source.OpenConnectionAsync(token);
        await using var tx = await connection.BeginTransactionAsync(token);
        await LockOrderAsync(connection, tx, message.OrderId, token);
        await using (var check = new NpgsqlCommand("SELECT decision IS NOT NULL OR settlement IS NOT NULL FROM promotion_order_workflows WHERE order_id=@id", connection, tx))
        {
            check.Parameters.AddWithValue("id", message.OrderId);
            if (await check.ExecuteScalarAsync(token) is true) return;
        }

        IntegrationEvent result;
        if (message.CustomerId == Guid.Empty || message.Lines is null || message.Lines.Length == 0 ||
            message.Lines.Any(l => l.ProductId == Guid.Empty || l.CategoryIds is null || l.Quantity <= 0 || l.UnitPrice < 0))
            result = new OrderPromotionRejectedIntegrationEvent(message.OrderId, "Invalid promotion request.");
        else
        {
            try
            {
                var hold = await store.ReserveAsync(new ReservePromotionRequest(message.OrderId, message.CustomerId,
                    message.CouponCode, message.Lines), connection, tx, token);
                result = new OrderPromotionValidatedIntegrationEvent(message.OrderId, hold?.PromotionId,
                    hold?.Id, hold?.DiscountAmount ?? 0, hold?.ExpiresAt);
            }
            catch (InvalidOperationException e)
            {
                result = new OrderPromotionRejectedIntegrationEvent(message.OrderId, e.Message);
            }
        }
        var payload = JsonSerializer.Serialize(result, result.GetType(), Json);
        await using (var save = new NpgsqlCommand("""
            INSERT INTO promotion_order_workflows(order_id,decision) VALUES (@id,@decision)
            ON CONFLICT(order_id) DO UPDATE SET decision=EXCLUDED.decision
            """, connection, tx))
        {
            save.Parameters.AddWithValue("id", message.OrderId);
            save.Parameters.AddWithValue("decision", NpgsqlDbType.Jsonb, payload);
            await save.ExecuteNonQueryAsync(token);
        }
        await using (var outbox = new NpgsqlCommand("INSERT INTO promotion_outbox(id,event_type,payload) VALUES (@id,@type,@payload)", connection, tx))
        {
            outbox.Parameters.AddWithValue("id", result.Id);
            outbox.Parameters.AddWithValue("type", result.GetType().Name);
            outbox.Parameters.AddWithValue("payload", NpgsqlDbType.Jsonb, payload);
            await outbox.ExecuteNonQueryAsync(token);
        }
        await tx.CommitAsync(token);
    }

    public async Task SettleAsync(Guid orderId, bool redeem, CancellationToken token)
    {
        await using var connection = await source.OpenConnectionAsync(token);
        await using var tx = await connection.BeginTransactionAsync(token);
        await LockOrderAsync(connection, tx, orderId, token);
        await using (var global = new NpgsqlCommand("SELECT pg_advisory_xact_lock(84710231)", connection, tx))
            await global.ExecuteNonQueryAsync(token);
        var status = redeem ? "redeemed" : "released";
        await using (var check = new NpgsqlCommand("SELECT settlement FROM promotion_order_workflows WHERE order_id=@id", connection, tx))
        {
            check.Parameters.AddWithValue("id", orderId);
            var existing = await check.ExecuteScalarAsync(token) as string;
            if (existing == status) return;
            if (existing is not null) throw new InvalidOperationException("Conflicting promotion settlement.");
        }
        await using (var update = new NpgsqlCommand("UPDATE promotion_reservations SET status=@status WHERE order_id=@id AND status='held'", connection, tx))
        {
            update.Parameters.AddWithValue("status", status);
            update.Parameters.AddWithValue("id", orderId);
            await update.ExecuteNonQueryAsync(token);
        }
        await using (var save = new NpgsqlCommand("""
            INSERT INTO promotion_order_workflows(order_id,settlement) VALUES (@id,@status)
            ON CONFLICT(order_id) DO UPDATE SET settlement=EXCLUDED.settlement
            """, connection, tx))
        {
            save.Parameters.AddWithValue("id", orderId);
            save.Parameters.AddWithValue("status", status);
            await save.ExecuteNonQueryAsync(token);
        }
        await tx.CommitAsync(token);
    }

    private static async Task LockOrderAsync(NpgsqlConnection connection, NpgsqlTransaction tx, Guid id, CancellationToken token)
    {
        await using var cmd = new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended(@id, 2))", connection, tx);
        cmd.Parameters.AddWithValue("id", id.ToString());
        await cmd.ExecuteNonQueryAsync(token);
    }
}
