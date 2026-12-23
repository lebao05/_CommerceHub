using Cart.Application.Abstractions;
using MediatR;
using Cart.Domain;

namespace Cart.Application.Commands;

public sealed class SetCartQuantityCommandHandler(ICartRepository repository, IVariantCatalog catalog) : IRequestHandler<SetCartQuantityCommand, CartChange>
{
    private const int Attempts = 4;
    public async Task<CartChange> Handle(SetCartQuantityCommand request, CancellationToken token)
    {
        if (request.VariantId == Guid.Empty || request.Quantity <= 0) return new(CartChangeStatus.InvalidInput);
        var variants = await catalog.GetAsync([request.VariantId], token);
        if (!variants.TryGetValue(request.VariantId, out var variant)) return new(CartChangeStatus.VariantUnavailable);
        if (request.Quantity > variant.AvailableStock) return new(CartChangeStatus.InsufficientStock);
        for (var i = 0; i < Attempts; i++)
        {
            var cart = await repository.GetAsync(request.CustomerId, token);
            if (cart is null || !cart.SetQuantity(request.VariantId, request.Quantity)) return new(CartChangeStatus.ItemNotFound);
            var saved = await repository.SaveAsync(cart, token);
            if (saved is not null) return new(CartChangeStatus.Success, saved.Id, saved.Version);
        }
        return new(CartChangeStatus.Conflict);
    }
}

