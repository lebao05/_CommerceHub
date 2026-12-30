using Promotion.Application.Abstractions;
using Promotion.Application.IntegrationEvents;
using System.Text.Json;
using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EventBusRabbitmq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Promotion.Domain;
using Promotion.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Infrastructure.Outbox;
using MediatR;
using Promotion.Infrastructure.Eventing;
using BuildingBlocks.Infrastructure.EfCore;

namespace Promotion.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPromotionInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PromotionDb")
            ?? throw new InvalidOperationException("ConnectionStrings:PromotionDb is required.");
        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddDbContext<PromotionDbContext>(options => options.UseNpgsql(connectionString));
        services.AddUnitOfWork<PromotionDbContext>();
        services.AddScoped<PromotionRepository>();
        services.AddScoped<IPromotionRepository>(provider => provider.GetRequiredService<PromotionRepository>());
        services.AddScoped<IPromotionOrderSessionFactory, PromotionOrderSessionFactory>();
        services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(typeof(PromotionDecisionOutboxHandler).Assembly));
        services.AddOutboxProcessor<PromotionDbContext>();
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
            .AddSubscription<OrderCancelledIntegrationEvent, PromotionOrderSettlementHandler>()
            .AddSubscription<PaymentCompletedIntegrationEvent, PromotionOrderSettlementHandler>()
            .Services;
}

internal sealed class PromotionDatabaseInitializer(IServiceScopeFactory scopes) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<PromotionDbContext>().Database.MigrateAsync(cancellationToken);
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

