using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using ProductCatalog.Application.Queries;
using ProductCatalog.Domain.Errors;
using ProductCatalog.Domain.Repositories;

namespace ProductCatalog.Application.Commands;

public sealed class CreateProductMediaCommandHandler
    : IRequestHandler<CreateProductMediaCommand, Result<ProductMediaDto>>
{
    private readonly IProductRepository _productRepository;

    public CreateProductMediaCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<ProductMediaDto>> Handle(
        CreateProductMediaCommand request,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdWithMediaForUpdateAsync(
            request.ProductId,
            cancellationToken);
        if (product is null)
        {
            return Result<ProductMediaDto>.Failure(ProductErrors.NotFound);
        }

        var media = product.AddMedia(
            request.StorageKey,
            request.FileName,
            request.ContentType,
            request.SizeBytes,
            request.MediaType);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Result<ProductMediaDto>.Success(new ProductMediaDto(
            media.Id,
            media.MediaType.ToString(),
            media.StorageKey,
            media.FileName,
            media.ContentType,
            media.SizeBytes,
            media.DisplayOrder));
    }
}
