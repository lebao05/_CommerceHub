using MediatR;
using Cart.Domain;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Commands;

public sealed class ClearCartCommandHandler(ICartRepository repository) : IRequestHandler<ClearCartCommand, Result>
{
    private const int Attempts = 4;
    public async Task<Result> Handle(ClearCartCommand request, CancellationToken token)
    {
        for (var i = 0; i < Attempts; i++)
        {
            var cart = await repository.GetAsync(request.CustomerId, token);
            if (cart is null || await repository.DeleteAsync(cart, token)) return Result.Success();
        }
        return Result.Failure(CartErrors.ConcurrentChange);
    }
}
