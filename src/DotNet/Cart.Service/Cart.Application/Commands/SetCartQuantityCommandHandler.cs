using Cart.Application.Abstractions;
using MediatR;
using Cart.Domain;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed class SetCartQuantityCommandHandler(ICartRepository repository, IVariantCatalog catalog) : IRequestHandler<SetCartQuantityCommand, Result>
{
    private const int Attempts = 4;
    public async Task<Result> Handle(SetCartQuantityCommand request, CancellationToken token)
    {
        if (request.VariantId == Guid.Empty || request.Quantity <= 0) return Result.Failure(CartErrors.InvalidInput);
        var variants = await catalog.GetAsync([request.VariantId], token);
        if (!variants.TryGetValue(request.VariantId, out var variant)) return Result.Failure(CartErrors.VariantNotFound);
        if (request.Quantity > variant.AvailableStock) return Result.Failure(CartErrors.InsufficientStock);
        for (var i = 0; i < Attempts; i++)
        {
            var cart = await repository.GetAsync(request.CustomerId, token);
            if (cart is null || !cart.SetQuantity(request.VariantId, request.Quantity)) return Result.Failure(CartErrors.ItemNotFound);
            var saved = await repository.TrySaveAsync(cart, token);
            if (saved is not null) return Result.Success();
        }
        return Result.Failure(CartErrors.ConcurrentChange);
    }
}

