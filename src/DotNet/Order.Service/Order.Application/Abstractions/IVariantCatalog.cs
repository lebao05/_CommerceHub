namespace Order.Application.Abstractions;

/// <summary>A catalog line snapshot: the values written onto an order item at checkout.</summary>
public sealed record CatalogVariant(
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    decimal UnitPrice,
    IReadOnlyList<Guid> CategoryIds);

/// <summary>
/// Read-only catalog port. The implementation in Order.Infrastructure calls Merchandise over gRPC;
/// checkout uses it to snapshot product name and unit price before creating the order.
/// </summary>
public interface IVariantCatalog
{
    /// <summary>
    /// Returns the active variants for the requested ids, keyed by variant id. Ids that do not
    /// exist (or are inactive) are simply absent from the result.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, CatalogVariant>> GetVariantsAsync(
        IReadOnlyCollection<Guid> variantIds,
        CancellationToken cancellationToken = default);
}
