using BuildingBlocks.Core.Repositories;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Domain.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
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
