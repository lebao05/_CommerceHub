using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Repositories;
using Merchandise.Infrastructure.Persistence;

namespace Merchandise.Infrastructure.Repositories;

public class CategoryRepository : RepositoryBase<MerchandiseDbContext, Category>, ICategoryRepository
{
    public CategoryRepository(MerchandiseDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Category>> GetByParentIdAsync(Guid? parentId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Categories
            .Where(c => c.ParentId == parentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Category>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.Categories
            .Where(c => c.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AllExistAsync(
        IReadOnlyCollection<Guid> categoryIds,
        CancellationToken cancellationToken = default)
    {
        var distinctIds = categoryIds.Distinct().ToArray();
        return distinctIds.Length > 0 &&
            await DbContext.Categories.CountAsync(
                category => distinctIds.Contains(category.Id),
                cancellationToken) == distinctIds.Length;
    }

    public async Task<bool> HasProductsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.ProductCategories.AnyAsync(
            link => link.CategoryId == categoryId,
            cancellationToken);
    }
}
