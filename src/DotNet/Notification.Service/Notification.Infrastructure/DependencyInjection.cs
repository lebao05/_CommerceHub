using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.Extensions.DependencyInjection;
using Notification.Infrastructure.Persistence;

namespace Notification.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddPostgresDbContext<NotificationDbContext>(
            connectionString,
            registerDefaultTransactionBehavior: false);

        return services;
    }
}
