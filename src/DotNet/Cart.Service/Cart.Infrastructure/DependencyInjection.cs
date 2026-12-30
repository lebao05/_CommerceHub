using Cart.Application.Abstractions;
using Cart.Domain;
using Cart.Application;
using Cart.Infrastructure.Persistence;
using Cart.Infrastructure.Clients;
using CommerceHub.Merchandise.Variants.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Application.EventBus.Abstractions;
using Cart.Application.IntegrationEvents;
using Cart.Infrastructure.Eventing;

namespace Cart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCartInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CartDb")
            ?? throw new InvalidOperationException("ConnectionStrings:CartDb is required.");
        services.AddPostgresDbContext<CartDbContext>(connectionString);
        services.AddScoped<ICartRepository, PostgresCartRepository>();
        if (configuration.GetValue<bool>("InitializeDatabase"))
            services.AddHostedService<CartDatabaseInitializer>();

        services.AddScoped<IVariantCatalog, GrpcVariantCatalog>();
        var address = configuration["Services:Merchandise"];
        if (!Uri.TryCreate(address, UriKind.Absolute, out var merchandiseUri) ||
            (merchandiseUri.Scheme != Uri.UriSchemeHttp && merchandiseUri.Scheme != Uri.UriSchemeHttps))
            throw new InvalidOperationException("Services:Merchandise must be an absolute gRPC HTTP(S) URL.");
        services.AddGrpcClient<VariantLookup.VariantLookupClient>(options => options.Address = merchandiseUri);
        return services;
    }

    public static IServiceCollection AddCartEventBus(this IServiceCollection services, IConfiguration configuration) =>
        services.AddRabbitMqEventBus(configuration, "EventBus")
            .AddSubscription<OrderSubmittedCartIntegrationEvent, OrderSubmittedCartIntegrationEventHandler>()
            .Services;
}

internal sealed class CartDatabaseInitializer(IServiceScopeFactory scopes) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CartDbContext>();
        await db.Database.EnsureCreatedAsync(cancellationToken);
        await db.Database.ExecuteSqlRawAsync(
            "ALTER TABLE cart_items ADD COLUMN IF NOT EXISTS product_id uuid NULL",
            cancellationToken);
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}




