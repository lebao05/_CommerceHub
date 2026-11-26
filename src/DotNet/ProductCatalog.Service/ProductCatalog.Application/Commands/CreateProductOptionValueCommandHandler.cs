using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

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
        if (string.IsNullOrWhiteSpace(request.Value))
        {
            return Result<Guid>.Failure(ProductOptionErrors.ValueRequired);
        }

        if (request.Value.Length > MaximumValueLength)
        {
            return Result<Guid>.Failure(ProductOptionErrors.ValueTooLong);
        }

        var product = await _productRepository.GetByIdWithOptionsAsync(
            request.ProductId,
            cancellationToken);

        if (product is null)
        {
            return Result<Guid>.Failure(ProductOptionErrors.ProductNotFound);
        }

        var option = product.Options.FirstOrDefault(item => item.Id == request.OptionId);
        if (option is null)
        {
            return Result<Guid>.Failure(ProductOptionErrors.OptionNotFound);
        }

        if (option.Values.Any(value => value.Value == request.Value))
        {
            return Result<Guid>.Failure(ProductOptionErrors.ValueAlreadyExists);
        }

        var value = option.AddValue(request.Value);
        await _productRepository.EditAsync(product, cancellationToken: cancellationToken);

        return Result<Guid>.Success(value.Id);
    }
}
