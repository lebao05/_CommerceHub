using MediatR;
using Cart.Application.Abstractions;
using Cart.Domain;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;

namespace Cart.Application.Commands;

public sealed class ClearCartCommandHandler(ICartRepository repository, IUnitOfWork unitOfWork) : IRequestHandler<ClearCartCommand, Result>
{
    public async Task<Result> Handle(ClearCartCommand request, CancellationToken token)
    {
        var cart = await repository.GetAsync(request.CustomerId, token);
        if (cart is not null)
        {
            repository.Delete(cart);
            await unitOfWork.SaveChangesAsync(token);
        }
        return Result.Success();
    }
}
