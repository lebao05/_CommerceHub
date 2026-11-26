using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public sealed class DeleteProductOptionCommandHandler
    : IRequestHandler<DeleteProductOptionCommand, Result>
{
    private readonly IProductRepository _productRepository;

    public DeleteProductOptionCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result> Handle(
        DeleteProductOptionCommand request,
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

        var valueIds = option.Values.Select(value => value.Id).ToArray();
        if (await _productRepository.AreAnyOptionValuesAssignedToVariantsAsync(
            valueIds,
            cancellationToken))
        {
            return Result.Failure(ProductOptionErrors.OptionInUseConflict);
        }

        product.RemoveOption(option.Id);
        await _productRepository.EditAsync(product, cancellationToken: cancellationToken);

        return Result.Success();
    }
}
