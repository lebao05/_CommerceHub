using Cart.Application;
using Cart.Domain;
using Xunit;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Workflow.Tests;

public sealed class CartManagerTests
{
    [Fact]
    public async Task SetQuantityChecksStockAndUpdatesExistingItem()
    {
        var customer = Guid.NewGuid();
        var variant = Guid.NewGuid();
        var manager = new CartManager(new TestRepository(), new TestCatalog(variant));
        Assert.Equal(CartChangeStatus.Success, (await manager.AddAsync(customer, variant, 2, default)).Status);
        Assert.Equal(CartChangeStatus.InsufficientStock, (await manager.SetQuantityAsync(customer, variant, 6, default)).Status);
        Assert.Equal(CartChangeStatus.InvalidInput, (await manager.SetQuantityAsync(customer, variant, 0, default)).Status);
        Assert.Equal(CartChangeStatus.Success, (await manager.SetQuantityAsync(customer, variant, 4, default)).Status);
        Assert.Equal(4, Assert.Single((await manager.GetAsync(customer, default)).Items).Quantity);
    }

    [Fact]
    public async Task AddChecksStockAndGetUsesCurrentCatalogPrice()
    {
        var customer = Guid.NewGuid();
        var variant = Guid.NewGuid();
        var catalog = new TestCatalog(variant);
        var manager = new CartManager(new TestRepository(), catalog);
        Assert.Equal(CartChangeStatus.Success, (await manager.AddAsync(customer, variant, 2, default)).Status);
        Assert.Equal(CartChangeStatus.InsufficientStock, (await manager.AddAsync(customer, variant, 4, default)).Status);
        catalog.Price = 200;
        var view = await manager.GetAsync(customer, default);
        Assert.Equal(400m, view.Subtotal);
        Assert.Equal(200m, Assert.Single(view.Items).UnitPrice);
    }

    [Fact]
    public async Task MissingVariantRemainsVisibleAndCanBeRemoved()
    {
        var customer = Guid.NewGuid();
        var variant = Guid.NewGuid();
        var catalog = new TestCatalog(variant);
        var manager = new CartManager(new TestRepository(), catalog);
        await manager.AddAsync(customer, variant, 1, default);
        catalog.Exists = false;
        var view = await manager.GetAsync(customer, default);
        Assert.False(Assert.Single(view.Items).IsAvailable);
        Assert.Null(view.Subtotal);
        Assert.Equal(CartChangeStatus.Success, (await manager.RemoveAsync(customer, variant, default)).Status);
        Assert.Empty((await manager.GetAsync(customer, default)).Items);
    }

    private sealed class TestCatalog(Guid id) : IVariantCatalog
    {
        public decimal Price { get; set; } = 100;
        public bool Exists { get; set; } = true;
        public Task<IReadOnlyDictionary<Guid, CatalogVariant>> GetAsync(IReadOnlyCollection<Guid> ids,
            CancellationToken token = default)
        {
            IReadOnlyDictionary<Guid, CatalogVariant> result = Exists && ids.Contains(id)
                ? new Dictionary<Guid, CatalogVariant> { [id] = new(id, Guid.NewGuid(), "Product", Price, 5, []) }
                : new Dictionary<Guid, CatalogVariant>();
            return Task.FromResult(result);
        }
    }

    private sealed class TestRepository : ICartRepository
    {
        private CartEntity? _cart;
        private static CartEntity Copy(CartEntity cart, long version) =>
            CartEntity.Restore(cart.Id, cart.CustomerId, version, cart.CreatedAt, cart.UpdatedAt, cart.Items);
        public Task<CartEntity?> GetAsync(Guid customerId, CancellationToken token = default) =>
            Task.FromResult(_cart?.CustomerId == customerId ? Copy(_cart, _cart.Version) : null);
        public Task<CartEntity?> SaveAsync(CartEntity cart, CancellationToken token = default)
        {
            if ((_cart?.Version ?? 0) != cart.Version) return Task.FromResult<CartEntity?>(null);
            _cart = Copy(cart, cart.Version + 1);
            return Task.FromResult<CartEntity?>(Copy(_cart, _cart.Version));
        }
        public Task<bool> DeleteAsync(CartEntity cart, CancellationToken token = default)
        {
            if (_cart?.Version != cart.Version) return Task.FromResult(false);
            _cart = null;
            return Task.FromResult(true);
        }
    }
}
