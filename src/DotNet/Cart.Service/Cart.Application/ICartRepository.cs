using Cart.Domain.Entities;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Application;

public interface ICartRepository
{
    Task<CartEntity?> GetAsync(Guid customerId, CancellationToken cancellationToken = default);

    // Returns the saved cart with its new version, or null if another writer changed it.
    Task<CartEntity?> SaveAsync(CartEntity cart, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(CartEntity cart, CancellationToken cancellationToken = default);
}
