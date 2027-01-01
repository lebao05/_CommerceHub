namespace Cart.Application;

public sealed record CatalogOption(string Name, string Value);

public sealed record CartItemView(Guid VariantId, int Quantity, Guid? ProductId, string? ProductName,
    decimal? UnitPrice, decimal? AvailableStock, IReadOnlyList<CatalogOption> Options, bool IsAvailable, decimal? Subtotal);
public sealed record CartView(Guid? CartId, long Version, IReadOnlyList<CartItemView> Items,
    decimal? Subtotal, string Currency);



