using System.Text.Json;
using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EventBusRabbitmq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Promotion.Domain;

namespace Promotion.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPromotionInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PromotionDb")
            ?? throw new InvalidOperationException("ConnectionStrings:PromotionDb is required.");
        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<PromotionStore>();
        services.AddSingleton<IPromotionRepository>(provider => provider.GetRequiredService<PromotionStore>());
        services.AddSingleton<PromotionWorkflow>();
        services.AddHostedService<PromotionOutboxWorker>();
        if (configuration.GetValue<bool>("InitializeDatabase"))
            services.AddHostedService<PromotionDatabaseInitializer>();
        return services;
    }

    public static IServiceCollection AddPromotionEventBus(this IServiceCollection services, IConfiguration configuration) =>
        services.AddRabbitMqEventBus(configuration, "EventBus")
            .ConfigureJsonOptions(options =>
            {
                options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.PropertyNameCaseInsensitive = true;
            })
            .AddSubscription<OrderStatusChangedToSubmittedIntegrationEvent, SubmittedOrderHandler>()
            .AddSubscription<OrderCancelledIntegrationEvent, CancelledOrderHandler>()
            .AddSubscription<PaymentCompletedIntegrationEvent, PaidOrderHandler>()
            .Services;
}

internal sealed class PromotionDatabaseInitializer(PromotionStore store) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => store.InitializeAsync(cancellationToken);
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
