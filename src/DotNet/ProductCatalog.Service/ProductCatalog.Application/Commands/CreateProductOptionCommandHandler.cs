using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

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

        if (product.Options.Any(option => option.Name == request.Name))
        {
            return Result<Guid>.Failure(ProductOptionErrors.OptionNameAlreadyExists);
        }

        if (product.Options.Count >= MaximumOptionCount)
        {
            return Result<Guid>.Failure(ProductOptionErrors.MaximumOptionsConflict);
        }

        var option = product.AddOption(request.Name);
        await _productRepository.EditAsync(product, cancellationToken: cancellationToken);

        return Result<Guid>.Success(option.Id);
    }
}
