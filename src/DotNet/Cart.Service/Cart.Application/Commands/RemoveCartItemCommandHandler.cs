using MediatR;
using Cart.Domain;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed class RemoveCartItemCommandHandler(ICartRepository repository) : IRequestHandler<RemoveCartItemCommand, Result>
{
    private const int Attempts = 4;
    public async Task<Result> Handle(RemoveCartItemCommand request, CancellationToken token)
    {
        if (request.VariantId == Guid.Empty) return Result.Failure(CartErrors.InvalidInput);
        for (var i = 0; i < Attempts; i++)
        {
            var cart = await repository.GetAsync(request.CustomerId, token);
            if (cart is null || !cart.RemoveItem(request.VariantId)) return Result.Failure(CartErrors.ItemNotFound);
            var saved = await repository.TrySaveAsync(cart, token);
            if (saved is not null) return Result.Success();
        }
        return Result.Failure(CartErrors.ConcurrentChange);
    }
}
