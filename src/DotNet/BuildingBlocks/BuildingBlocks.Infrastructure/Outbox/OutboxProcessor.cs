using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class OutboxProcessor<TDbContext> : BackgroundService
    where TDbContext : OutboxDbContextBase
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessor<TDbContext>> _logger;

    public OutboxProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<OutboxProcessor<TDbContext>> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await ProcessBatchAsync(stoppingToken))
                {
                    continue;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed while processing the outbox batch.");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task<bool> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TDbContext>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var strategy = dbContext.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(() => ProcessBatchCoreAsync(dbContext, mediator, cancellationToken));
    }

    private async Task<bool> ProcessBatchCoreAsync(
        TDbContext dbContext, IMediator mediator, CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var now = global::System.DateTime.UtcNow;
        var messages = await dbContext.OutboxMessages
            .FromSqlInterpolated($@"
                SELECT *
                FROM outbox_messages
                WHERE published_at IS NULL AND next_attempt_at <= {now}
                ORDER BY created_at
                LIMIT 20
                FOR UPDATE SKIP LOCKED")
            .ToListAsync(cancellationToken);

        if (messages.Count == 0)
        {
            await transaction.CommitAsync(cancellationToken);
            return false;
        }

        foreach (var message in messages)
        {
            try
            {
                await mediator.Publish(new EventWrapper(message.DeserializeDomainEvent()), cancellationToken);
                message.MarkPublished(global::System.DateTime.UtcNow);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var delaySeconds = Math.Min(5 * Math.Pow(2, Math.Min(message.Attempts, 10)), 3600);
                message.ScheduleRetry(global::System.DateTime.UtcNow.AddSeconds(delaySeconds));
                _logger.LogError(
                    exception,
                    "Failed to publish outbox message {OutboxMessageId} of type {MessageType}; attempt {Attempt} will retry at {NextAttemptAt}.",
                    message.Id,
                    message.MessageType,
                    message.Attempts,
                    message.NextAttemptAt);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }
}
