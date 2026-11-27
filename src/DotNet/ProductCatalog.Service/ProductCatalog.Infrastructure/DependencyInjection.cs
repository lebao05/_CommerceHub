using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using BuildingBlocks.Infrastructure.EfCore;
using BuildingBlocks.Infrastructure.FileStorage;
using ProductCatalog.Infrastructure.Behaviors;
using ProductCatalog.Infrastructure.Persistence;
using ProductCatalog.Infrastructure.Repositories;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        IConfiguration configuration)
    {
        // Add DbContext with TxBehavior
        services.AddPostgresDbContext<ProductCatalogDbContext>(
            connectionString,
            registerDefaultTransactionBehavior: false);

        services.AddAwsS3FileStorage(configuration);

        // Register our own TxBehavior to override the one in BuildingBlocks (which has issues)
        services.AddScoped(typeof(MediatR.IPipelineBehavior<,>), typeof(ProductCatalog.Infrastructure.Behaviors.TxBehavior<,>));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();

        return services;
    }
}
