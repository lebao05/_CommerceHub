using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using BuildingBlocks.Infrastructure.EfCore;
using BuildingBlocks.Infrastructure.Outbox;
using Merchandise.Infrastructure.Eventing;
using BuildingBlocks.Infrastructure.FileStorage;
using Merchandise.Infrastructure.Behaviors;
using Merchandise.Infrastructure.Persistence;
using Merchandise.Infrastructure.Repositories;
using Merchandise.Domain.Repositories;

namespace Merchandise.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        IConfiguration configuration)
    {
        // Add DbContext with TxBehavior
        services.AddPostgresDbContext<MerchandiseDbContext>(
            connectionString,
            registerDefaultTransactionBehavior: false);

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(StockResultOutboxHandler).Assembly));
        services.AddOutboxProcessor<MerchandiseDbContext>();
        services.AddAwsS3FileStorage(configuration);

        // Register our own TxBehavior to override the one in BuildingBlocks (which has issues)
        services.AddScoped(typeof(MediatR.IPipelineBehavior<,>), typeof(Merchandise.Infrastructure.Behaviors.TxBehavior<,>));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();

        return services;
    }
}
