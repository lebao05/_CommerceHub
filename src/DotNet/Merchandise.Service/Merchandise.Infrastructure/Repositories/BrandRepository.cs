using BuildingBlocks.Infrastructure.EfCore;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Repositories;
using Merchandise.Infrastructure.Persistence;

namespace Merchandise.Infrastructure.Repositories;

public class BrandRepository : RepositoryBase<MerchandiseDbContext, Brand>, IBrandRepository
{
    public BrandRepository(MerchandiseDbContext dbContext) : base(dbContext)
    {
    }
}
