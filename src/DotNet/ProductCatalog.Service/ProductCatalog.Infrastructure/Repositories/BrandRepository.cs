using BuildingBlocks.Infrastructure.EfCore;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Infrastructure.Repositories;

public class BrandRepository : RepositoryBase<ProductCatalogDbContext, Brand>, IBrandRepository
{
    public BrandRepository(ProductCatalogDbContext dbContext) : base(dbContext)
    {
    }
}
