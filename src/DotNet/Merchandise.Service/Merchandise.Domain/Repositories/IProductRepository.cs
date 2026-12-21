using BuildingBlocks.Core.Repositories;
using Merchandise.Domain.Entities;

namespace Merchandise.Domain.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    void AddStockItems(IEnumerable<ProductVariant> variants);
    void TrackNewOption(ProductOption option);
    void TrackNewOptionValue(ProductOptionValue value);
    Task<StockItem?> GetStockForUpdateAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Variant rows joined with their owning product, restricted to the given variant ids. Used to
    /// snapshot product name and price for other services; no tracking, since it is read-only.
    /// </summary>
    Task<IReadOnlyList<VariantSnapshotRow>> GetVariantSnapshotsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Product>> GetAllWithOptionsAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetByIdWithOptionsAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdWithMediaForUpdateAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdWithCategoriesAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdWithOptionsForUpdateAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<bool> IsOptionValueAssignedToVariantAsync(Guid optionValueId, CancellationToken cancellationToken = default);
    Task<bool> AreAnyOptionValuesAssignedToVariantsAsync(
        IReadOnlyCollection<Guid> optionValueIds,
        CancellationToken cancellationToken = default);
    Task<Product?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetFeaturedAsync(int limit, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
}
