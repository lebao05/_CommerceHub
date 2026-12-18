using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Errors;
using Merchandise.Domain.Repositories;

namespace Merchandise.Application.Commands;

public sealed class UpdateProductOptionCommandHandler
    : IRequestHandler<UpdateProductOptionCommand, Result>
{
    private const int MaximumNameLength = 100;
    private readonly IProductRepository _productRepository;

    public UpdateProductOptionCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result> Handle(
        UpdateProductOptionCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure(ProductOptionErrors.NameRequired);
        }

        if (request.Name.Length > MaximumNameLength)
        {
            return Result.Failure(ProductOptionErrors.NameTooLong);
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

        if (product.Options.Any(item => item.Id != option.Id && item.Name == request.Name))
        {
            return Result.Failure(ProductOptionErrors.OptionNameAlreadyExists);
        }

        option.UpdateName(request.Name);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
