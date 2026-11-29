using BuildingBlocks.Infrastructure.EfCore;

namespace Merchandise.Infrastructure.Persistence;

public class MerchandiseDbContextFactory : DbContextDesignFactoryBase<MerchandiseDbContext>
{
    public MerchandiseDbContextFactory() : base("ProductCatalogDb")
    {
    }
}
