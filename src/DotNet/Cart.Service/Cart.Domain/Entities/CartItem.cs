namespace Cart.Domain.Entities;

public sealed class CartItem
{
    public Guid VariantId { get; }
    public int Quantity { get; }

    public CartItem(Guid variantId, int quantity)
    {
        if (variantId == Guid.Empty) throw new ArgumentException("A variant is required.", nameof(variantId));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        VariantId = variantId;
        Quantity = quantity;
    }
}
