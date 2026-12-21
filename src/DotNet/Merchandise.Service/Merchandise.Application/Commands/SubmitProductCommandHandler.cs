using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Enums;
using Merchandise.Domain.Errors;
using Merchandise.Domain.Repositories;

namespace Merchandise.Application.Commands;

public sealed class SubmitProductCommandHandler(IProductRepository products)
    : IRequestHandler<SubmitProductCommand, Result>, IRequestHandler<UpdateVariantStockCommand, Result>
{
    public async Task<Result> Handle(SubmitProductCommand request, CancellationToken token)
    {
        var product = await products.GetByIdWithOptionsForUpdateAsync(request.ProductId, token);
        if (product is null) return Result.Failure(ProductErrors.NotFound);
        if (product.Status != ProductStatus.Draft) return Result.Failure(ProductErrors.InvalidStatus);
        try { products.AddStockItems(product.Submit(request.Price)); }
        catch (InvalidOperationException) { return Result.Failure(ProductErrors.InvalidVariants); }
        await products.SaveChangesAsync(token);
        return Result.Success();
    }

    public async Task<Result> Handle(UpdateVariantStockCommand request, CancellationToken token)
    {
        var product = await products.GetByIdWithOptionsForUpdateAsync(request.ProductId, token);
        if (product is null) return Result.Failure(ProductErrors.NotFound);
        if (!product.RequiresGeneratedVariants) return Result.Failure(ProductErrors.InvalidStatus);
        var variant = product.Variants.FirstOrDefault(variant => variant.Id == request.VariantId);
        if (variant is null)
            return Result.Failure(ProductErrors.VariantNotFound);
        if (!product.HasCompleteVariant(variant)) return Result.Failure(ProductErrors.InvalidVariants);
        var stock = await products.GetStockForUpdateAsync(request.VariantId, token);
        if (stock is null) return Result.Failure(ProductErrors.VariantNotFound);
        try { stock.Adjust(request.OnHand, "catalog-admin"); }
        catch (InvalidOperationException) { return Result.Failure(ProductErrors.InvalidStock); }
        catch (ArgumentOutOfRangeException) { return Result.Failure(ProductErrors.InvalidStock); }
        await products.SaveChangesAsync(token);
        return Result.Success();
    }
}
