using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public sealed class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IBrandRepository _brandRepository;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBrandRepository brandRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _brandRepository = brandRepository;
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

        var product = await _productRepository.GetByIdWithCategoriesAsync(
            request.Id,
            cancellationToken);
        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound);
        }

        var categoryIds = request.CategoryIds.Distinct().ToArray();
        if (categoryIds.Length == 0)
        {
            return Result.Failure(ProductErrors.CategoryRequired);
        }

        if (!await _categoryRepository.AllExistAsync(categoryIds, cancellationToken))
        {
            return Result.Failure(ProductErrors.CategoryNotFound);
        }

        if (request.BrandId.HasValue &&
            !await _brandRepository.AnyAsync(brand => brand.Id == request.BrandId.Value, cancellationToken))
        {
            return Result.Failure(ProductErrors.BrandNotFound);
        }

        var productWithSlug = await _productRepository.GetBySlugAsync(
            request.Slug,
            cancellationToken);
        if (productWithSlug is not null && productWithSlug.Id != product.Id)
        {
            return Result.Failure(ProductErrors.SlugAlreadyExists);
        }

        product.UpdateBasicInfo(request.Name, request.Slug, request.Description);
        product.SetCategories(categoryIds);
        if (request.BrandId.HasValue || request.ClearBrand)
        {
            product.SetBrand(request.BrandId);
        }

        await _productRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
