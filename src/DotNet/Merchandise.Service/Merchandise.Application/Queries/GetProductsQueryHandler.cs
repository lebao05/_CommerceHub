using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Merchandise.Domain.Entities;
using Merchandise.Domain.Errors;
using Merchandise.Domain.Repositories;

namespace Merchandise.Application.Queries;

public sealed class GetProductsQueryHandler
    : IRequestHandler<GetProductsQuery, Result<List<ProductDto>>>,
      IRequestHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<List<ProductDto>>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllWithOptionsAsync(cancellationToken);
        return Result<List<ProductDto>>.Success(products.Select(ToDto).ToList());
    }

    public async Task<Result<ProductDto>> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdWithOptionsAsync(
            request.Id,
            cancellationToken);

        return product is null
            ? Result<ProductDto>.Failure(ProductErrors.NotFound)
            : Result<ProductDto>.Success(ToDto(product));
    }

    private static ProductDto ToDto(Product product)
    {
        var categoryIds = product.CategoryIds;
        return new ProductDto(
            product.Id,
            product.Name,
            product.Slug,
            categoryIds[0],
            categoryIds,
            product.BrandId,
            product.Description,
            product.Status.ToString(),
            product.IsFeatured,
            product.Options
                .OrderBy(option => option.Created)
                .Select(option => new ProductOptionDto(
                    option.Id,
                    option.Name,
                    option.Values
                        .OrderBy(value => value.Created)
                        .Select(value => new ProductOptionValueDto(value.Id, value.Value, value.Price))
                        .ToList()))
                .ToList(),
            product.Media
                .OrderBy(media => media.DisplayOrder)
                .Select(media => new ProductMediaDto(
                    media.Id,
                    media.MediaType.ToString(),
                    media.StorageKey,
                    media.FileName,
                    media.ContentType,
                    media.SizeBytes,
                    media.DisplayOrder))
                .ToList(),
            product.Variants.OrderBy(variant => variant.DisplayOrder)
                .Select(variant => new ProductVariantDto(variant.Id, variant.Price, variant.IsActive,
                    variant.Options.Select(link => link.OptionValueId).ToArray())).ToArray());
    }
}
