using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Errors;
using Merchandise.Domain.Repositories;
using Merchandise.Domain.Enums;

namespace Merchandise.Application.Commands;

public sealed class CreateProductOptionValueCommandHandler
    : IRequestHandler<CreateProductOptionValueCommand, Result<Guid>>
{
    private const int MaximumValueLength = 100;
    private readonly IProductRepository _productRepository;

    public CreateProductOptionValueCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<Guid>> Handle(
        CreateProductOptionValueCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Price is null or < 0) return Result<Guid>.Failure(ProductOptionErrors.InvalidPrice);
        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return Result<Guid>.Failure(ProductOptionErrors.ValueRequired);
        }

        if (request.Value.Length > MaximumValueLength)
        {
            return Result<Guid>.Failure(ProductOptionErrors.ValueTooLong);
        }

        var product = await _productRepository.GetByIdWithOptionsForUpdateAsync(
            request.ProductId,
            cancellationToken);

        if (product is null)
        {
            return Result<Guid>.Failure(ProductOptionErrors.ProductNotFound);
        }

        if (product.Status == ProductStatus.Archived)
            return Result<Guid>.Failure(ProductErrors.InvalidStatus);

        var option = product.Options.FirstOrDefault(item => item.Id == request.OptionId);
        if (option is null)
        {
            return Result<Guid>.Failure(ProductOptionErrors.OptionNotFound);
        }

        if (option.Values.Any(value => string.Equals(value.Value, request.Value.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return Result<Guid>.Failure(ProductOptionErrors.ValueAlreadyExists);
        }

        var value = option.AddValue(request.Value.Trim(), request.Price.Value);
        if (product.RequiresGeneratedVariants)
        {
            if (product.Variants.Count == 0) return Result<Guid>.Failure(ProductErrors.InvalidVariants);
            try { _productRepository.AddStockItems(product.GenerateMissingVariants(product.Variants.OrderBy(v => v.DisplayOrder).First().Price)); }
            catch (InvalidOperationException) { return Result<Guid>.Failure(ProductErrors.InvalidVariants); }
        }
        _productRepository.TrackNewOptionValue(value);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(value.Id);
    }
}
