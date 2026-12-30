using Cart.Application.Abstractions;
using MediatR;
using Cart.Domain;
using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application.Queries;

public sealed class GetCartQueryHandler(ICartRepository repository, IVariantCatalog catalog) : IRequestHandler<GetCartQuery, Result<CartView>>
{
    public async Task<Result<CartView>> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await repository.GetAsync(request.CustomerId, cancellationToken);
        if (cart is null || cart.Items.Count == 0)
            return Result<CartView>.Success(new(cart?.Id, cart?.Version ?? 0, [], 0, "VND"));
        var variants = await catalog.GetAsync(cart.Items.Select(item => item.VariantId).ToArray(), cancellationToken);
        var items = cart.Items.Select(item =>
        {
            if (!variants.TryGetValue(item.VariantId, out var variant)) return new CartItemView(item.VariantId, item.Quantity, item.ProductId, null, null, null, [], false, null);
            return new CartItemView(item.VariantId, item.Quantity, variant.ProductId, variant.ProductName, variant.UnitPrice,
                variant.AvailableStock, variant.Options, variant.AvailableStock >= item.Quantity, variant.UnitPrice * item.Quantity);
        }).ToArray();
        return Result<CartView>.Success(new(cart.Id, cart.Version, items,
            items.Any(item => item.Subtotal is null) ? null : items.Sum(item => item.Subtotal!.Value), "VND"));
    }
}

