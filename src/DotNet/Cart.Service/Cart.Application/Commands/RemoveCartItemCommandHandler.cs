using MediatR;
using Cart.Domain;

namespace Cart.Application.Commands;

public sealed class RemoveCartItemCommandHandler(ICartRepository repository) : IRequestHandler<RemoveCartItemCommand, CartChange>
{
    private const int Attempts = 4;
    public async Task<CartChange> Handle(RemoveCartItemCommand request, CancellationToken token)
    {
        if (request.VariantId == Guid.Empty) return new(CartChangeStatus.InvalidInput);
        for (var i = 0; i < Attempts; i++)
        {
            var cart = await repository.GetAsync(request.CustomerId, token);
            if (cart is null || !cart.RemoveItem(request.VariantId)) return new(CartChangeStatus.ItemNotFound);
            var saved = await repository.SaveAsync(cart, token);
            if (saved is not null) return new(CartChangeStatus.Success, saved.Id, saved.Version);
        }
        return new(CartChangeStatus.Conflict);
    }
}
