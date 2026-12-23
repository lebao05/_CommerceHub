using Cart.Domain;
using System.Text.Json;
using Cart.Application;
using Cart.Domain.Entities;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Infrastructure.Redis;

public sealed class RedisCartRepository(IConnectionMultiplexer redis, IOptions<CartRedisOptions> options)
    : ICartRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly TimeSpan _ttl = TimeSpan.FromDays(options.Value.TtlDays);
    private IDatabase Database => redis.GetDatabase();

    // Compare both ID and version so an expired and recreated cart cannot be overwritten.
    private const string SaveScript = """
        local current = redis.call('GET', KEYS[1])
        if ARGV[1] == '0' then
            if current then return 0 end
        else
            if not current then return 0 end
            local doc = cjson.decode(current)
            if doc.cartId ~= ARGV[2] or doc.version ~= tonumber(ARGV[1]) then return 0 end
        end
        redis.call('SET', KEYS[1], ARGV[3], 'PX', ARGV[4])
        return 1
        """;

    private const string DeleteScript = """
        local current = redis.call('GET', KEYS[1])
        if not current then return 0 end
        local doc = cjson.decode(current)
        if doc.cartId ~= ARGV[1] or doc.version ~= tonumber(ARGV[2]) then return 0 end
        return redis.call('DEL', KEYS[1])
        """;

    public async Task<CartEntity?> GetAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var value = await Database.StringGetAsync(Key(customerId)).WaitAsync(cancellationToken);
        if (value.IsNull) return null;
        var document = JsonSerializer.Deserialize<CartDocument>((string)value!, Json)
            ?? throw new InvalidOperationException("Invalid cart document.");
        if (document.CustomerId != customerId || document.Version < 1)
            throw new InvalidOperationException("Invalid cart ownership or version.");
        return document.ToCart();
    }

    public async Task<CartEntity?> SaveAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // Redis Lua represents numbers as doubles.
        if (cart.Version >= 9_007_199_254_740_991L) throw new InvalidOperationException("Cart version limit reached.");
        var document = CartDocument.FromCart(cart, cart.Version + 1);
        var result = await Database.ScriptEvaluateAsync(SaveScript,
            [Key(cart.CustomerId)],
            [cart.Version, cart.Id.ToString("D"), JsonSerializer.Serialize(document, Json), (long)_ttl.TotalMilliseconds])
            .WaitAsync(cancellationToken);
        return (long)result == 1 ? document.ToCart() : null;
    }

    public async Task<bool> DeleteAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (cart.Version == 0) return false;
        var result = await Database.ScriptEvaluateAsync(DeleteScript,
            [Key(cart.CustomerId)], [cart.Id.ToString("D"), cart.Version]).WaitAsync(cancellationToken);
        return (long)result == 1;
    }

    private static RedisKey Key(Guid customerId)
    {
        if (customerId == Guid.Empty) throw new ArgumentException("Customer ID is required.", nameof(customerId));
        return $"cart:{{{customerId:D}}}";
    }

    private sealed record ItemDocument(Guid VariantId, int Quantity);
    private sealed record CartDocument(Guid CartId, Guid CustomerId, ItemDocument[] Items,
        long Version, DateTime CreatedAt, DateTime UpdatedAt)
    {
        public static CartDocument FromCart(CartEntity cart, long version) =>
            new(cart.Id, cart.CustomerId, cart.Items.Select(item => new ItemDocument(item.VariantId, item.Quantity)).ToArray(),
                version, cart.CreatedAt, cart.UpdatedAt);

        public CartEntity ToCart() => CartEntity.Restore(CartId, CustomerId, Version, CreatedAt, UpdatedAt,
            Items.Select(item => new CartItem(item.VariantId, item.Quantity)));
    }
}
