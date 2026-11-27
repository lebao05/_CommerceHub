using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Repositories;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Infrastructure.Repositories;

public class ProductRepository : RepositoryBase<ProductCatalogDbContext, Product>, IProductRepository
{
    public ProductRepository(ProductCatalogDbContext dbContext) : base(dbContext)
    {
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        DbContext.SaveChangesAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetAllWithOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .Include(product => product.Options)
                .ThenInclude(option => option.Values)
            .Include(product => product.CategoryLinks)
            .Include(product => product.Media)
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdWithOptionsAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .Include(product => product.Options)
                .ThenInclude(option => option.Values)
            .Include(product => product.CategoryLinks)
            .Include(product => product.Media)
            .SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);
    }

    public async Task<Product?> GetByIdWithMediaForUpdateAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var product = await DbContext.Products
            .FromSqlInterpolated($"SELECT * FROM products WHERE id = {productId} FOR UPDATE")
            .Include(item => item.Media)
            .SingleOrDefaultAsync(cancellationToken);

        return product;
    }

    public async Task<Product?> GetByIdWithCategoriesAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .Include(product => product.CategoryLinks)
            .SingleOrDefaultAsync(product => product.Id == productId, cancellationToken);
    }

    public async Task<Product?> GetByIdWithOptionsForUpdateAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var product = await DbContext.Products
            .FromSqlInterpolated($"SELECT * FROM products WHERE id = {productId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);

        if (product is null)
        {
            return null;
        }

        await DbContext.Products
            .Include(item => item.Options)
                .ThenInclude(option => option.Values)
            .Include(item => item.CategoryLinks)
            .SingleAsync(item => item.Id == productId, cancellationToken);

        return product;
    }

    public async Task<bool> IsOptionValueAssignedToVariantAsync(
        Guid optionValueId,
        CancellationToken cancellationToken = default)
    {
        return await DbContext.ProductVariantOptions
            .AnyAsync(option => option.OptionValueId == optionValueId, cancellationToken);
    }

    public async Task<bool> AreAnyOptionValuesAssignedToVariantsAsync(
        IReadOnlyCollection<Guid> optionValueIds,
        CancellationToken cancellationToken = default)
    {
        return optionValueIds.Count > 0 &&
            await DbContext.ProductVariantOptions
                .AnyAsync(option => optionValueIds.Contains(option.OptionValueId), cancellationToken);
    }

    public async Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .Where(product =>
                product.CategoryId == categoryId ||
                product.CategoryLinks.Any(link => link.CategoryId == categoryId))
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetFeaturedAsync(int limit, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .Where(p => p.IsFeatured)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Product>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .Where(p => p.Name.Contains(query) || (p.Description != null && p.Description.Contains(query)))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .AnyAsync(p => p.Slug == slug, cancellationToken);
    }
}
