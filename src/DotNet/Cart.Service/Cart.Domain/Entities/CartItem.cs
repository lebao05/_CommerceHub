namespace Cart.Domain.Entities;

public sealed class CartItem
{
    public Guid? ProductId { get; private set; }
    public Guid VariantId { get; }
    public int Quantity { get; private set; }

    public CartItem(Guid? productId, Guid variantId, int quantity)
    {
        if (productId == Guid.Empty) throw new ArgumentException("A product is required when provided.", nameof(productId));
        if (variantId == Guid.Empty) throw new ArgumentException("A variant is required.", nameof(variantId));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ProductId = productId;
        VariantId = variantId;
        Quantity = quantity;
    }

    internal void SetQuantity(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        Quantity = quantity;
    }
}
