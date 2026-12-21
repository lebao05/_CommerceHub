using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Errors;
using Merchandise.Domain.Repositories;
using Merchandise.Domain.Enums;

namespace Merchandise.Application.Commands;

public sealed class CreateProductOptionCommandHandler
    : IRequestHandler<CreateProductOptionCommand, Result<Guid>>
{
    private const int MaximumOptionCount = 3;
    private const int MaximumNameLength = 100;
    private readonly IProductRepository _productRepository;

    public CreateProductOptionCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<Guid>> Handle(
        CreateProductOptionCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<Guid>.Failure(ProductOptionErrors.NameRequired);
        }

        if (request.Name.Length > MaximumNameLength)
        {
            return Result<Guid>.Failure(ProductOptionErrors.NameTooLong);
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
        var values = (request.Values ?? []).Select(value => value is null
            ? new ProductOptionValueInput("", null)
            : new ProductOptionValueInput(value.Value?.Trim() ?? "", value.Price)).ToArray();
        if (values.Any(value => value.Price is null or < 0))
            return Result<Guid>.Failure(ProductOptionErrors.InvalidPrice);
        if (values.Any(value => value.Value.Length is 0 or > 100) ||
            values.Select(value => value.Value).Distinct(StringComparer.OrdinalIgnoreCase).Count() != values.Length)
            return Result<Guid>.Failure(ProductOptionErrors.ValueAlreadyExists);
        var existingValue = Array.FindIndex(values, value =>
            string.Equals(value.Value, request.ExistingVariantsValue?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (product.RequiresGeneratedVariants && (existingValue < 0 || product.Variants.Count == 0))
            return Result<Guid>.Failure(ProductErrors.InvalidVariants);

        if (product.Options.Any(option => string.Equals(option.Name, request.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return Result<Guid>.Failure(ProductOptionErrors.OptionNameAlreadyExists);
        }

        if (product.Options.Count >= MaximumOptionCount)
        {
            return Result<Guid>.Failure(ProductOptionErrors.MaximumOptionsConflict);
        }

        var option = product.AddOption(request.Name.Trim());
        var addedValues = values.Select(value => option.AddValue(value.Value, value.Price)).ToArray();
        if (product.RequiresGeneratedVariants)
        {
            // Preserve existing variant IDs and stock under the explicitly selected value.
            foreach (var variant in product.Variants) variant.AddOption(addedValues[existingValue].Id);
            try { _productRepository.AddStockItems(product.GenerateMissingVariants(product.Variants.OrderBy(v => v.DisplayOrder).First().Price)); }
            catch (InvalidOperationException) { return Result<Guid>.Failure(ProductErrors.InvalidVariants); }
        }
        _productRepository.TrackNewOption(option);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(option.Id);
    }
}
