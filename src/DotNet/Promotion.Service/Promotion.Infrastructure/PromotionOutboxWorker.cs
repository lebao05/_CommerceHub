using System.Text.Json;
using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Application.EventBus.Events;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Promotion.Infrastructure;

public sealed class PromotionOutboxWorker(NpgsqlDataSource source, IEventBus bus, ILogger<PromotionOutboxWorker> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try { await PublishBatchAsync(stoppingToken); }
            catch (Exception e) when (!stoppingToken.IsCancellationRequested)
            { logger.LogError(e, "Promotion outbox scan failed."); }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task PublishBatchAsync(CancellationToken token)
    {
        await using var connection = await source.OpenConnectionAsync(token);
        await using var tx = await connection.BeginTransactionAsync(token);
        var messages = new List<(Guid Id, string Type, string Payload)>();
        await using (var select = new NpgsqlCommand("SELECT id,event_type,payload::text FROM promotion_outbox WHERE published_at IS NULL ORDER BY created_at LIMIT 20 FOR UPDATE SKIP LOCKED", connection, tx))
        await using (var reader = await select.ExecuteReaderAsync(token))
            while (await reader.ReadAsync(token)) messages.Add((reader.GetGuid(0), reader.GetString(1), reader.GetString(2)));
        foreach (var message in messages)
        {
            try
            {
                IntegrationEvent integrationEvent = message.Type switch
                {
                    nameof(OrderPromotionValidatedIntegrationEvent) => JsonSerializer.Deserialize<OrderPromotionValidatedIntegrationEvent>(message.Payload, PromotionWorkflow.Json)!,
                    nameof(OrderPromotionRejectedIntegrationEvent) => JsonSerializer.Deserialize<OrderPromotionRejectedIntegrationEvent>(message.Payload, PromotionWorkflow.Json)!,
                    _ => throw new InvalidOperationException("Unknown promotion outbox event.")
                };
                await bus.PublishAsync(integrationEvent);
                await using var mark = new NpgsqlCommand("UPDATE promotion_outbox SET published_at=now() WHERE id=@id", connection, tx);
                mark.Parameters.AddWithValue("id", message.Id);
                await mark.ExecuteNonQueryAsync(token);
            }
            catch (Exception e) when (!token.IsCancellationRequested)
            { logger.LogError(e, "Could not publish promotion outbox message {MessageId}", message.Id); }
        }
        await tx.CommitAsync(token);
    }
}
