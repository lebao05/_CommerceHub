using Cart.Domain;
using Cart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Infrastructure.Persistence;

public sealed class PostgresCartRepository(CartDbContext db) : ICartRepository
{
    public async Task<CartEntity?> GetAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        var row = await db.Carts.AsNoTracking().Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken);
        return row is null ? null : CartEntity.Restore(row.Id, row.CustomerId, row.Version, AsUtc(row.CreatedAt),
            AsUtc(row.UpdatedAt), row.Items.Select(x => new CartItem(x.VariantId, x.Quantity)));
    }

    public async Task<CartEntity?> TrySaveAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        var nextVersion = checked(cart.Version + 1);
        if (cart.Version == 0)
        {
            var inserted = await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO carts (id, customer_id, version, created_at, updated_at)
                VALUES ({cart.Id}, {cart.CustomerId}, {nextVersion}, {cart.CreatedAt}, {cart.UpdatedAt})
                ON CONFLICT (customer_id) DO NOTHING
                """, cancellationToken);
            if (inserted != 1) return null;
        }
        else
        {
            var changed = await db.Carts.Where(x => x.Id == cart.Id && x.CustomerId == cart.CustomerId && x.Version == cart.Version)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Version, nextVersion)
                    .SetProperty(x => x.UpdatedAt, cart.UpdatedAt), cancellationToken);
            if (changed != 1) return null;
            await db.Items.Where(x => x.CartId == cart.Id).ExecuteDeleteAsync(cancellationToken);
        }
        db.Items.AddRange(cart.Items.Select(x => new CartItemRow { CartId = cart.Id, VariantId = x.VariantId, Quantity = x.Quantity }));
        return CartEntity.Restore(cart.Id, cart.CustomerId, nextVersion, cart.CreatedAt, cart.UpdatedAt, cart.Items);
    }

    public async Task<bool> DeleteAsync(CartEntity cart, CancellationToken cancellationToken = default)
    {
        if (cart.Version == 0) return false;
        return await db.Carts.Where(x => x.Id == cart.Id && x.CustomerId == cart.CustomerId && x.Version == cart.Version)
            .ExecuteDeleteAsync(cancellationToken) == 1;
    }

    private static DateTime AsUtc(DateTime value) => value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);
}
