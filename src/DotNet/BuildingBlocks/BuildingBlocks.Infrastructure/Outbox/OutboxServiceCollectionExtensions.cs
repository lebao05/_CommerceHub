using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.Outbox;

public static class OutboxServiceCollectionExtensions
{
    public static IServiceCollection AddOutboxProcessor<TDbContext>(this IServiceCollection services)
        where TDbContext : OutboxDbContextBase
    {
        services.AddHostedService<OutboxProcessor<TDbContext>>();
        return services;
    }
}
