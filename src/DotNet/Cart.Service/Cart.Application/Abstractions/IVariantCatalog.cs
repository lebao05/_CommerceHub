using Cart.Application.Abstractions;
namespace Cart.Application.Abstractions;

public sealed record CatalogOption(string Name, string Value);
public sealed record CatalogVariant(Guid VariantId, Guid ProductId, string ProductName, decimal UnitPrice,
    decimal AvailableStock, IReadOnlyList<CatalogOption> Options);

public interface IVariantCatalog
{
    Task<IReadOnlyDictionary<Guid, CatalogVariant>> GetAsync(IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default);
}

public sealed class CatalogUnavailableException(Exception innerException)
    : Exception("Merchandise is unavailable.", innerException);


