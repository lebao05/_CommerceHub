using Cart.Application.Abstractions;
using MediatR;
using Cart.Domain;
using CartEntity = Cart.Domain.Entities.Cart;
using BuildingBlocks.Core.Domain.Shared;
using BuildingBlocks.Core.Repositories;

namespace Cart.Application.Commands;

public sealed class AddCartItemCommandHandler(ICartRepository repository, IVariantCatalog catalog, IUnitOfWork unitOfWork) : IRequestHandler<AddCartItemCommand, Result>
{
    public async Task<Result> Handle(AddCartItemCommand request, CancellationToken token)
    {
        if (request.VariantId == Guid.Empty || request.Quantity <= 0) return Result.Failure(CartErrors.InvalidInput);
        var variants = await catalog.GetAsync([request.VariantId], token);
        if (!variants.TryGetValue(request.VariantId, out var variant)) return Result.Failure(CartErrors.VariantNotFound);
        var existingCart = await repository.GetAsync(request.CustomerId, token);
        var cart = existingCart ?? CartEntity.Create(request.CustomerId);
        var existing = cart.Items.FirstOrDefault(item => item.VariantId == request.VariantId);
        var total = (long)(existing?.Quantity ?? 0) + request.Quantity;
        if (total > int.MaxValue || (existing is null && cart.Items.Count >= CartEntity.MaximumItems)) return Result.Failure(CartErrors.InvalidInput);
        if (total > variant.AvailableStock) return Result.Failure(CartErrors.InsufficientStock);
        cart.AddItem(variant.ProductId, request.VariantId, request.Quantity);
        if (existingCart is null) repository.Add(cart);
        await unitOfWork.SaveChangesAsync(token);
        return Result.Success();
    }
}

