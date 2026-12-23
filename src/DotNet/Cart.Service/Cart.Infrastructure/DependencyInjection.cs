using Cart.Application.Abstractions;
using Cart.Domain;
using Cart.Application;
using Cart.Infrastructure.Redis;
using Cart.Infrastructure.Clients;
using CommerceHub.Merchandise.Variants.V1;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using BuildingBlocks.Application.EventBus.Abstractions;
using Order.Application.IntegrationEvents;
using Cart.Infrastructure.Eventing;

namespace Cart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCartInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CartRedisOptions>()
            .Bind(configuration.GetSection("CartRedis"))
            .Validate(options => !string.IsNullOrWhiteSpace(options.ConnectionString), "Redis connection string is required.")
            .Validate(options => options.TtlDays is > 0 and <= 365, "Cart TTL must be between 1 and 365 days.")
            .ValidateOnStart();
        services.AddSingleton<IConnectionMultiplexer>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<CartRedisOptions>>().Value;
            var redisOptions = ConfigurationOptions.Parse(settings.ConnectionString);
            redisOptions.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(redisOptions);
        });
        services.AddSingleton<ICartRepository, RedisCartRepository>();

        services.AddScoped<IVariantCatalog, GrpcVariantCatalog>();
        services.AddScoped<OrderSubmittedCartIntegrationEventHandler>();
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




