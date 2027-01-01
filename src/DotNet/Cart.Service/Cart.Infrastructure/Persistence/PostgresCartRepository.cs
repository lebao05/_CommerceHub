using Cart.Application.Abstractions;
using Cart.Domain;
using Cart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Infrastructure.Persistence;

public sealed class PostgresCartRepository(CartDbContext db) : ICartRepository
{
    public Task<CartEntity?> GetAsync(Guid customerId, CancellationToken cancellationToken = default) =>
        db.Carts.Include(cart => cart.Items)
            .SingleOrDefaultAsync(cart => cart.CustomerId == customerId, cancellationToken);

    public void Add(CartEntity cart) => db.Carts.Add(cart);

    public void Delete(CartEntity cart) => db.Carts.Remove(cart);
}
