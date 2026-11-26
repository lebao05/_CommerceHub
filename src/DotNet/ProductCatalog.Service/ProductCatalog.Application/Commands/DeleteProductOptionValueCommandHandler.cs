using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public sealed class DeleteProductOptionValueCommandHandler
    : IRequestHandler<DeleteProductOptionValueCommand, Result>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductOptionValueCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result> Handle(
        DeleteProductOptionValueCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdWithOptionsAsync(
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

        if (await _productRepository.IsOptionValueAssignedToVariantAsync(
            value.Id,
            cancellationToken))
        {
            return Result.Failure(ProductOptionErrors.ValueInUseConflict);
        }

        option.RemoveValue(value.Id);
        await _productRepository.EditAsync(product, cancellationToken: cancellationToken);

        return Result.Success();
    }
}
