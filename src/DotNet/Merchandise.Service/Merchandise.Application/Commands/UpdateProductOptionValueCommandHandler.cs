using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Errors;
using Merchandise.Domain.Repositories;

namespace Merchandise.Application.Commands;

public sealed class UpdateProductOptionValueCommandHandler
    : IRequestHandler<UpdateProductOptionValueCommand, Result>
{
    private const int MaximumValueLength = 100;
    private readonly IProductRepository _productRepository;

    public UpdateProductOptionValueCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result> Handle(
        UpdateProductOptionValueCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Price is null or < 0) return Result.Failure(ProductOptionErrors.InvalidPrice);
        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return Result.Failure(ProductOptionErrors.ValueRequired);
        }

        if (request.Value.Length > MaximumValueLength)
        {
            return Result.Failure(ProductOptionErrors.ValueTooLong);
        }

        var product = await _productRepository.GetByIdWithOptionsForUpdateAsync(
            request.ProductId,
            cancellationToken);

        if (product is null)
        {
            return Result.Failure(ProductOptionErrors.ProductNotFound);
        }

        var option = product.Options.FirstOrDefault(item => item.Id == request.OptionId);
        if (option is null)
        {
            return Result.Failure(ProductOptionErrors.OptionNotFound);
        }

        var value = option.Values.FirstOrDefault(item => item.Id == request.ValueId);
        if (value is null)
        {
            return Result.Failure(ProductOptionErrors.ValueNotFound);
        }

        if (option.Values.Any(item => item.Id != value.Id && item.Value == request.Value))
        {
            return Result.Failure(ProductOptionErrors.ValueAlreadyExists);
        }

        value.UpdateValue(request.Value);
        value.UpdatePrice(request.Price.Value);
        if (product.RequiresGeneratedVariants && product.Options.SelectMany(item => item.Values).All(item => item.Price.HasValue))
        {
            try { _productRepository.AddStockItems(product.GenerateMissingVariants(product.Variants.FirstOrDefault()?.Price ?? request.Price.Value)); }
            catch (InvalidOperationException) { return Result.Failure(ProductErrors.InvalidVariants); }
        }
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
