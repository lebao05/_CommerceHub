namespace Cart.Domain.Entities;

public sealed class Cart
{
    public const int MaximumItems = 100;
    private readonly List<CartItem> _items = [];
    public Guid Id { get; }
    public Guid CustomerId { get; }
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();
    public long Version { get; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; private set; }

    private Cart(Guid id, Guid customerId, long version, DateTime createdAt, DateTime updatedAt)
    {
        if (id == Guid.Empty || customerId == Guid.Empty) throw new ArgumentException("Cart and customer IDs are required.");
        if (version < 0) throw new ArgumentOutOfRangeException(nameof(version));
        if (createdAt.Kind != DateTimeKind.Utc || updatedAt.Kind != DateTimeKind.Utc || updatedAt < createdAt)
            throw new ArgumentException("Cart timestamps must be UTC and ordered.");
        Id = id;
        CustomerId = customerId;
        Version = version;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Cart Create(Guid customerId)
    {
        var now = DateTime.UtcNow;
        return new Cart(Guid.NewGuid(), customerId, 0, now, now);
    }

    public static Cart Restore(Guid id, Guid customerId, long version, DateTime createdAt,
        DateTime updatedAt, IEnumerable<CartItem> items)
    {
        var cart = new Cart(id, customerId, version, createdAt, updatedAt);
        foreach (var item in items)
        {
            if (cart._items.Count >= MaximumItems)
                throw new ArgumentException("Cart is full.", nameof(items));
            if (cart._items.Any(existing => existing.VariantId == item.VariantId))
                throw new ArgumentException("Duplicate variant in cart.", nameof(items));
            cart._items.Add(item);
        }
        return cart;
    }

    public void AddItem(Guid variantId, int quantity)
    {
        var item = new CartItem(variantId, quantity);
        var index = _items.FindIndex(existing => existing.VariantId == variantId);
        if (index < 0)
        {
            if (_items.Count >= MaximumItems) throw new InvalidOperationException("Cart is full.");
            _items.Add(item);
        }
        else _items[index] = new CartItem(variantId, checked(_items[index].Quantity + quantity));
        Touch();
    }

    public bool SetQuantity(Guid variantId, int quantity)
    {
        var item = new CartItem(variantId, quantity);
        var index = _items.FindIndex(existing => existing.VariantId == variantId);
        if (index < 0) return false;
        _items[index] = item;
        Touch();
        return true;
    }

    public bool RemoveItem(Guid variantId)
    {
        if (_items.RemoveAll(item => item.VariantId == variantId) == 0) return false;
        Touch();
        return true;
    }

    public void Clear()
    {
        _items.Clear();
        Touch();
    }

    private void Touch()
    {
        var now = DateTime.UtcNow;
        if (now > UpdatedAt) UpdatedAt = now;
    }
}
