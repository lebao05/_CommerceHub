using Cart.Domain.Entities;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Domain;

public interface ICartRepository
{
    Task<CartEntity?> GetAsync(Guid customerId, CancellationToken cancellationToken = default);
    void Add(CartEntity cart);
    void Delete(CartEntity cart);
}

