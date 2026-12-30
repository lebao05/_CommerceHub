using Cart.Domain.Entities;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Domain;

public interface ICartRepository
{
    Task<CartEntity?> GetAsync(Guid customerId, CancellationToken cancellationToken = default);

    // Applies the cart's version-checked changes and returns its next version, or null on conflict.
    Task<CartEntity?> TrySaveAsync(CartEntity cart, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(CartEntity cart, CancellationToken cancellationToken = default);
}

