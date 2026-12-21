using BuildingBlocks.Core.Domain;
using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Infrastructure.Outbox;

public abstract class OutboxDbContextBase : AppDbContextBase
{
    protected OutboxDbContextBase(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
    }

    public override int SaveChanges() => SaveChanges(acceptAllChangesOnSuccess: true);

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        var (entities, messages) = AddDomainEventsToOutbox();

        try
        {
            var result = base.SaveChanges(acceptAllChangesOnSuccess);
            ClearDomainEvents(entities);
            return result;
        }
        catch
        {
            OutboxMessages.RemoveRange(messages);
            throw;
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        SaveChangesAsync(acceptAllChangesOnSuccess: true, cancellationToken);

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        var (entities, messages) = AddDomainEventsToOutbox();

        try
        {
            var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            ClearDomainEvents(entities);
            return result;
        }
        catch
        {
            OutboxMessages.RemoveRange(messages);
            throw;
        }
    }

    private (IEntityWithDomainEvents[] Entities, OutboxMessage[] Messages) AddDomainEventsToOutbox()
    {
        var entities = ChangeTracker
            .Entries<IEntityWithDomainEvents>()
            .Where(entry => entry.Entity.DomainEvents.Count > 0)
            .Select(entry => entry.Entity)
            .ToArray();

        var messages = entities
            .SelectMany(entity => entity.DomainEvents)
            .Select(OutboxMessage.FromDomainEvent)
            .ToArray();

        OutboxMessages.AddRange(messages);
        return (entities, messages);
    }

    private static void ClearDomainEvents(IEnumerable<IEntityWithDomainEvents> entities)
    {
        foreach (var entity in entities)
        {
            entity.DomainEvents.Clear();
        }
    }
}
