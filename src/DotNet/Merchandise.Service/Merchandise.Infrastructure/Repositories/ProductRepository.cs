using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Repositories;
using Merchandise.Infrastructure.Persistence;

namespace Merchandise.Infrastructure.Repositories;

public class ProductRepository : RepositoryBase<MerchandiseDbContext, Product>, IProductRepository
{
    public ProductRepository(MerchandiseDbContext dbContext) : base(dbContext)
    {
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        DbContext.SaveChangesAsync(cancellationToken);

    public void AddStockItems(IEnumerable<ProductVariant> variants)
    {
        var created = variants.ToArray();
        DbContext.ProductVariants.AddRange(created);
        DbContext.StockItems.AddRange(created.Select(variant => StockItem.Create(variant.Id)));
    }

    public void TrackNewOption(ProductOption option) => DbContext.ProductOptions.Add(option);
    public void TrackNewOptionValue(ProductOptionValue value) => DbContext.ProductOptionValues.Add(value);

    public Task<StockItem?> GetStockForUpdateAsync(Guid variantId, CancellationToken cancellationToken = default) =>
        DbContext.StockItems.FromSqlInterpolated($"SELECT * FROM stock_items WHERE variant_id = {variantId} FOR UPDATE")
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<VariantSnapshotRow>> GetVariantSnapshotsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default)
    {
        return await BuildVariantSnapshotsQuery(DbContext, variantIds)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    internal static IQueryable<VariantSnapshotRow> BuildVariantSnapshotsQuery(
        MerchandiseDbContext db, IReadOnlyCollection<Guid> variantIds)
    {
        return from variant in db.ProductVariants
                      join product in db.Products on variant.ProductId equals product.Id
                      where variantIds.Contains(variant.Id) &&
                            (product.Status == Domain.Enums.ProductStatus.Submitted || product.Status == Domain.Enums.ProductStatus.Active) &&
                            variant.Options.Count == product.Options.Count &&
                            product.Options.All(option => option.Values.Any(value =>
                                variant.Options.Any(link => link.OptionValueId == value.Id)))
                      select new VariantSnapshotRow(
                          variant.Id,
                          product.Id,
                          product.Name,
                          variant.Price,
                          variant.IsActive,
                          product.CategoryLinks.Select(link => link.CategoryId).ToArray(),
                          db.StockItems.Where(stock => stock.VariantId == variant.Id)
                              .Select(stock => (decimal?)(stock.OnHand - stock.Reserved)).FirstOrDefault() ?? 0m,
                          (from option in product.Options
                           from value in option.Values
                           where variant.Options.Any(link => link.OptionValueId == value.Id)
                           orderby option.Name
                           select new VariantOptionRow(option.Name, value.Value)).ToArray());
    }

    public async Task<IReadOnlyList<Product>> GetAllWithOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .AsSplitQuery()
            .Include(product => product.Options)
                .ThenInclude(option => option.Values)
            .Include(product => product.Variants).ThenInclude(variant => variant.Options)
            .Include(product => product.CategoryLinks)
            .Include(product => product.Media)
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Product?> GetByIdWithOptionsAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Products
            .AsSplitQuery()
            .Include(product => product.Options)
                .ThenInclude(option => option.Values)
            .Include(product => product.Variants).ThenInclude(variant => variant.Options)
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
            .AsSplitQuery()
            .Include(item => item.Options)
                .ThenInclude(option => option.Values)
            .Include(item => item.Variants).ThenInclude(variant => variant.Options)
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
            .Where(product => product.CategoryLinks.Any(link => link.CategoryId == categoryId))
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
