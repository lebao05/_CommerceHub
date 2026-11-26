using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public sealed class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<Result> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure(ProductErrors.NameRequired);
        }

        if (string.IsNullOrWhiteSpace(request.Slug))
        {
            return Result.Failure(ProductErrors.SlugRequired);
        }

        var product = await _productRepository.FindById(request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound);
        }

        if (!await _categoryRepository.AnyAsync(
                category => category.Id == request.CategoryId,
                cancellationToken))
        {
            return Result.Failure(ProductErrors.CategoryNotFound);
        }

        var productWithSlug = await _productRepository.GetBySlugAsync(
            request.Slug,
            cancellationToken);
        if (productWithSlug is not null && productWithSlug.Id != product.Id)
        {
            return Result.Failure(ProductErrors.SlugAlreadyExists);
        }

        product.UpdateBasicInfo(request.Name, request.Slug, request.Description);
        product.UpdateCategory(request.CategoryId);

        await _productRepository.EditAsync(product, cancellationToken: cancellationToken);

        return Result.Success();
    }
}
