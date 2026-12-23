using Cart.Domain.Entities;
using Xunit;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Workflow.Tests;

public sealed class CartTests
{
    [Fact]
    public void AddMergesQuantitiesForSameVariant()
    {
        var cart = CartEntity.Create(Guid.NewGuid());
        var variantId = Guid.NewGuid();
        cart.AddItem(variantId, 2);
        cart.AddItem(variantId, 3);
        Assert.Equal(5, Assert.Single(cart.Items).Quantity);
        Assert.Equal(0, cart.Version);
    }

    [Fact]
    public void InvalidItemsAreRejected()
    {
        var cart = CartEntity.Create(Guid.NewGuid());
        Assert.Throws<ArgumentException>(() => cart.AddItem(Guid.Empty, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => cart.AddItem(Guid.NewGuid(), 0));
        Assert.Empty(cart.Items);
    }

    [Fact]
    public void QuantityCanBeChangedAndItemRemoved()
    {
        var cart = CartEntity.Create(Guid.NewGuid());
        var variantId = Guid.NewGuid();
        cart.AddItem(variantId, 2);
        Assert.True(cart.SetQuantity(variantId, 4));
        Assert.Equal(4, Assert.Single(cart.Items).Quantity);
        Assert.True(cart.RemoveItem(variantId));
        Assert.False(cart.RemoveItem(variantId));
        Assert.Empty(cart.Items);
    }

    [Fact]
    public void RestoreRejectsDuplicateVariants()
    {
        var now = DateTime.UtcNow;
        var item = new CartItem(Guid.NewGuid(), 1);
        Assert.Throws<ArgumentException>(() =>
            CartEntity.Restore(Guid.NewGuid(), Guid.NewGuid(), 1, now, now, [item, item]));
    }

    [Fact]
    public void CartRejectsMoreThanMaximumItems()
    {
        var cart = CartEntity.Create(Guid.NewGuid());
        for (var index = 0; index < CartEntity.MaximumItems; index++)
            cart.AddItem(Guid.NewGuid(), 1);

        Assert.Throws<InvalidOperationException>(() => cart.AddItem(Guid.NewGuid(), 1));
        Assert.Equal(CartEntity.MaximumItems, cart.Items.Count);
    }
}
