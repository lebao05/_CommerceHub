using MediatR;
using Cart.Application.Abstractions;
using Cart.Domain;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;

namespace Cart.Application.Commands;

public sealed class RemoveCartItemCommandHandler(ICartRepository repository, IUnitOfWork unitOfWork) : IRequestHandler<RemoveCartItemCommand, Result>
{
    public async Task<Result> Handle(RemoveCartItemCommand request, CancellationToken token)
    {
        if (request.VariantId == Guid.Empty) return Result.Failure(CartErrors.InvalidInput);
        var cart = await repository.GetAsync(request.CustomerId, token);
        if (cart is null || !cart.RemoveItem(request.VariantId)) return Result.Failure(CartErrors.ItemNotFound);
        await unitOfWork.SaveChangesAsync(token);
        return Result.Success();
    }
}
