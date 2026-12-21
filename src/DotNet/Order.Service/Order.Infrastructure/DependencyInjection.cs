using BuildingBlocks.Infrastructure.EfCore;
using BuildingBlocks.Infrastructure.FileStorage;
using BuildingBlocks.Infrastructure.Outbox;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Order.Application.Abstractions;
using Order.Infrastructure.Behaviors;
using Order.Infrastructure.Clients;
using Order.Infrastructure.Eventing;
using Order.Infrastructure.FileStorage;
using Order.Infrastructure.Persistence;
using Order.Infrastructure.Persistence.Repositories;
using CommerceHub.Merchandise.Variants.V1;

namespace Order.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediatR(typeof(OrderDomainEventIntegrationHandler).Assembly);
        var connectionString = configuration.GetConnectionString("OrderDb")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:OrderDb must be configured for the Order service.");

        services.AddPostgresDbContext<OrderDbContext>(
            connectionString,
            registerDefaultTransactionBehavior: false);
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(OrderTransactionBehavior<,>));
        services.AddOutboxProcessor<OrderDbContext>();
        services.AddAwsS3FileStorage(configuration);
        services.AddScoped<IOrderFileStorage, OrderFileStorage>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderReviewRepository, OrderReviewRepository>();
        services.AddScoped<IOrderHistoryReader, OrderHistoryReader>();
        services.AddScoped<IVariantCatalog, VariantCatalogClient>();

        var merchandiseUrl = configuration["Services:Merchandise"]
            ?? throw new InvalidOperationException(
                "Services:Merchandise must be configured: the Merchandise gRPC endpoint used to snapshot order lines.");

        services.AddGrpcClient<VariantLookup.VariantLookupClient>(options =>
        {
            options.Address = new Uri(merchandiseUrl);
        });

        return services;
    }
}
