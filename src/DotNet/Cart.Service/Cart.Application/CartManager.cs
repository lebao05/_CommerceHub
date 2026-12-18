using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Application;

public enum CartChangeStatus { Success, InvalidInput, VariantUnavailable, InsufficientStock, ItemNotFound, Conflict }
public sealed record CartChange(CartChangeStatus Status, Guid? CartId = null, long? Version = null);
public sealed record CartItemView(Guid VariantId, int Quantity, Guid? ProductId, string? ProductName,
    decimal? UnitPrice, decimal? AvailableStock, IReadOnlyList<CatalogOption> Options, bool IsAvailable, decimal? Subtotal);
public sealed record CartView(Guid? CartId, long Version, IReadOnlyList<CartItemView> Items,
    decimal? Subtotal, string Currency);

public sealed class CartManager(ICartRepository repository, IVariantCatalog catalog)
{
    private const int MaxItems = 100;
    private const int Attempts = 4;

    public async Task<CartView> GetAsync(Guid customerId, CancellationToken token)
    {
        var cart = await repository.GetAsync(customerId, token);
        if (cart is null || cart.Items.Count == 0) return new(cart?.Id, cart?.Version ?? 0, [], 0, "VND");
        var variants = await catalog.GetAsync(cart.Items.Select(item => item.VariantId).ToArray(), token);
        var items = cart.Items.Select(item =>
        {
            if (!variants.TryGetValue(item.VariantId, out var variant))
                return new CartItemView(item.VariantId, item.Quantity, null, null, null, null, [], false, null);
            var available = variant.AvailableStock >= item.Quantity;
            return new CartItemView(item.VariantId, item.Quantity, variant.ProductId, variant.ProductName,
                variant.UnitPrice, variant.AvailableStock, variant.Options, available,
                variant.UnitPrice * item.Quantity);
        }).ToArray();
        return new(cart.Id, cart.Version, items,
            items.Any(item => item.Subtotal is null) ? null : items.Sum(item => item.Subtotal!.Value), "VND");
    }

    public async Task<CartChange> AddAsync(Guid customerId, Guid variantId, int quantity, CancellationToken token)
    {
        if (variantId == Guid.Empty || quantity <= 0) return new(CartChangeStatus.InvalidInput);
        var variants = await catalog.GetAsync([variantId], token);
        if (!variants.TryGetValue(variantId, out var variant)) return new(CartChangeStatus.VariantUnavailable);
        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var cart = await repository.GetAsync(customerId, token) ?? CartEntity.Create(customerId);
            var existing = cart.Items.FirstOrDefault(item => item.VariantId == variantId);
            var total = (long)(existing?.Quantity ?? 0) + quantity;
            if (total > int.MaxValue || (existing is null && cart.Items.Count >= MaxItems))
                return new(CartChangeStatus.InvalidInput);
            if (total > variant.AvailableStock) return new(CartChangeStatus.InsufficientStock);
            cart.AddItem(variantId, quantity);
            var saved = await repository.SaveAsync(cart, token);
            if (saved is not null) return new(CartChangeStatus.Success, saved.Id, saved.Version);
        }
        return new(CartChangeStatus.Conflict);
    }

    public async Task<CartChange> SetQuantityAsync(Guid customerId, Guid variantId, int quantity, CancellationToken token)
    {
        if (variantId == Guid.Empty || quantity <= 0) return new(CartChangeStatus.InvalidInput);
        var variants = await catalog.GetAsync([variantId], token);
        if (!variants.TryGetValue(variantId, out var variant)) return new(CartChangeStatus.VariantUnavailable);
        if (quantity > variant.AvailableStock) return new(CartChangeStatus.InsufficientStock);
        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var cart = await repository.GetAsync(customerId, token);
            if (cart is null || !cart.SetQuantity(variantId, quantity)) return new(CartChangeStatus.ItemNotFound);
            var saved = await repository.SaveAsync(cart, token);
            if (saved is not null) return new(CartChangeStatus.Success, saved.Id, saved.Version);
        }
        return new(CartChangeStatus.Conflict);
    }

    public async Task<CartChange> RemoveAsync(Guid customerId, Guid variantId, CancellationToken token)
    {
        if (variantId == Guid.Empty) return new(CartChangeStatus.InvalidInput);
        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var cart = await repository.GetAsync(customerId, token);
            if (cart is null || !cart.RemoveItem(variantId)) return new(CartChangeStatus.ItemNotFound);
            var saved = await repository.SaveAsync(cart, token);
            if (saved is not null) return new(CartChangeStatus.Success, saved.Id, saved.Version);
        }
        return new(CartChangeStatus.Conflict);
    }

    public async Task<CartChange> ClearAsync(Guid customerId, CancellationToken token)
    {
        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var cart = await repository.GetAsync(customerId, token);
            if (cart is null || await repository.DeleteAsync(cart, token)) return new(CartChangeStatus.Success);
        }
        return new(CartChangeStatus.Conflict);
    }
}
