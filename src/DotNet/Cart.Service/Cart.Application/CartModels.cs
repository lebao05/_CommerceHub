using Cart.Application.Abstractions;
using Cart.Application;

namespace Cart.Application;

public enum CartChangeStatus { Success, InvalidInput, VariantUnavailable, InsufficientStock, ItemNotFound, Conflict }
public sealed record CartChange(CartChangeStatus Status, Guid? CartId = null, long? Version = null);
public sealed record CartItemView(Guid VariantId, int Quantity, Guid? ProductId, string? ProductName,
    decimal? UnitPrice, decimal? AvailableStock, IReadOnlyList<CatalogOption> Options, bool IsAvailable, decimal? Subtotal);
public sealed record CartView(Guid? CartId, long Version, IReadOnlyList<CartItemView> Items,
    decimal? Subtotal, string Currency);



