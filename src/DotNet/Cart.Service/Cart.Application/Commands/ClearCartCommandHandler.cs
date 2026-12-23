using MediatR;
using Cart.Domain;

namespace Cart.Application.Commands;

public sealed class ClearCartCommandHandler(ICartRepository repository) : IRequestHandler<ClearCartCommand, CartChange>
{
    private const int Attempts = 4;
    public async Task<CartChange> Handle(ClearCartCommand request, CancellationToken token)
    {
        for (var i = 0; i < Attempts; i++)
        {
            var cart = await repository.GetAsync(request.CustomerId, token);
            if (cart is null || await repository.DeleteAsync(cart, token)) return new(CartChangeStatus.Success);
        }
        return new(CartChangeStatus.Conflict);
    }
}
