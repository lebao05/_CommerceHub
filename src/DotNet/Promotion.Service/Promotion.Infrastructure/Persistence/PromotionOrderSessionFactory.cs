using System.Text.Json;
using BuildingBlocks.Application.EventBus.Events;
using BuildingBlocks.Infrastructure.Outbox;
using Npgsql;
using NpgsqlTypes;
using Promotion.Application;
using Promotion.Application.Abstractions;
using Promotion.Domain.Events;

namespace Promotion.Infrastructure.Persistence;

public sealed class PromotionOrderSessionFactory(NpgsqlDataSource source, PromotionRepository repository)
    : IPromotionOrderSessionFactory
{
    public async Task<IPromotionOrderSession> BeginAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var connection = await source.OpenConnectionAsync(cancellationToken);
        try
        {
            var transaction = await connection.BeginTransactionAsync(cancellationToken);
            await using var command = new NpgsqlCommand(
                "SELECT pg_advisory_xact_lock(hashtextextended(@id, 2))", connection, transaction);
            command.Parameters.AddWithValue("id", orderId.ToString());
            await command.ExecuteNonQueryAsync(cancellationToken);
            return new PromotionOrderSession(connection, transaction, repository);
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }

    private sealed class PromotionOrderSession(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        PromotionRepository repository) : IPromotionOrderSession
    {
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public async Task<bool> HasDecisionOrSettlementAsync(Guid orderId, CancellationToken cancellationToken)
        {
            await using var command = new NpgsqlCommand(
                "SELECT decision IS NOT NULL OR settlement IS NOT NULL FROM promotion_order_workflows WHERE order_id=@id",
                connection, transaction);
            command.Parameters.AddWithValue("id", orderId);
            return await command.ExecuteScalarAsync(cancellationToken) is true;
        }

        public Task<PromotionReservation?> ReserveAsync(ReservePromotionRequest request,
            CancellationToken cancellationToken) =>
            repository.ReserveAsync(request, connection, transaction, cancellationToken);

        public async Task SaveDecisionAsync(Guid orderId, IntegrationEvent decision,
            PromotionDecisionRecordedDomainEvent domainEvent, CancellationToken cancellationToken)
        {
            var payload = JsonSerializer.Serialize(decision, decision.GetType(), Json);
            await using (var save = new NpgsqlCommand("""
                INSERT INTO promotion_order_workflows(order_id,decision) VALUES (@id,@decision)
                ON CONFLICT(order_id) DO UPDATE SET decision=EXCLUDED.decision
                """, connection, transaction))
            {
                save.Parameters.AddWithValue("id", orderId);
                save.Parameters.AddWithValue("decision", NpgsqlDbType.Jsonb, payload);
                await save.ExecuteNonQueryAsync(cancellationToken);
            }

            var outboxMessage = OutboxMessage.FromDomainEvent(domainEvent);
            await using var outbox = new NpgsqlCommand("""
                INSERT INTO outbox_messages
                    ("Id","MessageType","Payload","Headers","CreatedAt","PublishedAt","Attempts","NextAttemptAt")
                VALUES (@id,@type,@payload,@headers,@created,NULL,@attempts,@next)
                """, connection, transaction);
            outbox.Parameters.AddWithValue("id", outboxMessage.Id);
            outbox.Parameters.AddWithValue("type", outboxMessage.MessageType);
            outbox.Parameters.AddWithValue("payload", NpgsqlDbType.Jsonb, outboxMessage.Payload);
            outbox.Parameters.AddWithValue("headers", NpgsqlDbType.Jsonb, outboxMessage.Headers);
            outbox.Parameters.AddWithValue("created", outboxMessage.CreatedAt);
            outbox.Parameters.AddWithValue("attempts", outboxMessage.Attempts);
            outbox.Parameters.AddWithValue("next", outboxMessage.NextAttemptAt);
            await outbox.ExecuteNonQueryAsync(cancellationToken);
        }

        public async Task<string?> GetSettlementAsync(Guid orderId, CancellationToken cancellationToken)
        {
            await using var command = new NpgsqlCommand(
                "SELECT settlement FROM promotion_order_workflows WHERE order_id=@id", connection, transaction);
            command.Parameters.AddWithValue("id", orderId);
            return await command.ExecuteScalarAsync(cancellationToken) as string;
        }

        public async Task SettleReservationAsync(Guid orderId, string status, CancellationToken cancellationToken)
        {
            await using (var global = new NpgsqlCommand("SELECT pg_advisory_xact_lock(84710231)", connection, transaction))
                await global.ExecuteNonQueryAsync(cancellationToken);

            await using (var update = new NpgsqlCommand(
                "UPDATE promotion_reservations SET status=@status WHERE order_id=@id AND status='held'",
                connection, transaction))
            {
                update.Parameters.AddWithValue("status", status);
                update.Parameters.AddWithValue("id", orderId);
                await update.ExecuteNonQueryAsync(cancellationToken);
            }

            await using var save = new NpgsqlCommand("""
                INSERT INTO promotion_order_workflows(order_id,settlement) VALUES (@id,@status)
                ON CONFLICT(order_id) DO UPDATE SET settlement=EXCLUDED.settlement
                """, connection, transaction);
            save.Parameters.AddWithValue("id", orderId);
            save.Parameters.AddWithValue("status", status);
            await save.ExecuteNonQueryAsync(cancellationToken);
        }

        public Task CommitAsync(CancellationToken cancellationToken) => transaction.CommitAsync(cancellationToken);

        public async ValueTask DisposeAsync()
        {
            await transaction.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
