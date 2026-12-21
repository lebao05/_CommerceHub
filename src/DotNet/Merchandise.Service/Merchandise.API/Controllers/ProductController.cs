using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using BuildingBlocks.Application.FileStorage;
using Merchandise.Application.Commands;
using Merchandise.API.Contracts;
using Merchandise.Application.Queries;
using Merchandise.Domain.Repositories;
using Merchandise.Domain.Enums;

namespace Merchandise.API.Controllers;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public sealed class ProductController : ApiController
{
    private readonly IFileStorage _fileStorage;
    private readonly IProductRepository _productRepository;
    private readonly ProductMediaUploadOptions _mediaUploadOptions;

    public ProductController(
        ISender sender,
        IFileStorage fileStorage,
        IProductRepository productRepository,
        IOptions<ProductMediaUploadOptions> mediaUploadOptions) : base(sender)
    {
        _fileStorage = fileStorage;
        _productRepository = productRepository;
        _mediaUploadOptions = mediaUploadOptions.Value;
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    [Authorize(Policy = "catalog-write")]
    [ProducesResponseType(typeof(ProductMediaUploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RequestSizeLimit(10 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(
        Guid id,
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        return await UploadMedia(
            id,
            file,
            ProductMediaType.Image,
            _mediaUploadOptions.ImageMaxBytes,
            _mediaUploadOptions.AllowedImageContentTypes,
            cancellationToken);
    }

    [HttpPost("{id:guid}/videos")]
    [Consumes("multipart/form-data")]
    [Authorize(Policy = "catalog-write")]
    [ProducesResponseType(typeof(ProductMediaUploadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RequestSizeLimit(100 * 1024 * 1024)]
    public async Task<IActionResult> UploadVideo(
        Guid id,
        [FromForm] IFormFile file,
        CancellationToken cancellationToken)
    {
        return await UploadMedia(
            id,
            file,
            ProductMediaType.Video,
            _mediaUploadOptions.VideoMaxBytes,
            _mediaUploadOptions.AllowedVideoContentTypes,
            cancellationToken);
    }

    [HttpGet]
    [Authorize(Policy = "catalog-read")]
    [ProducesResponseType(typeof(List<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductsQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = "catalog-read")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetProductByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    [HttpPost]
    [Authorize(Policy = "catalog-write")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateProductCommandTx(
                request.Name,
                request.Slug,
                ResolveCategoryIds(request.CategoryId, request.CategoryIds),
                request.Description,
                request.BrandId),
            cancellationToken);

        return result.IsSuccess
            ? Created($"/api/products/{result.Value}", new { id = result.Value })
            : HandleFailure(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = "catalog-write")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateProductCommand(
                id,
                request.Name,
                request.Slug,
                ResolveCategoryIds(request.CategoryId, request.CategoryIds),
                request.Description,
                request.BrandId,
                request.ClearBrand),
            cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpPost("{id:guid}/submit")]
    [Authorize(Policy = "catalog-write")]
    public async Task<IActionResult> Submit(Guid id, SubmitProductRequest request, CancellationToken token)
    {
        var result = await _sender.Send(new SubmitProductCommand(id, request.Price), token);
        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpPut("{id:guid}/variants/{variantId:guid}/stock")]
    [Authorize(Policy = "catalog-write")]
    public async Task<IActionResult> UpdateStock(Guid id, Guid variantId, UpdateVariantStockRequest request, CancellationToken token)
    {
        var result = await _sender.Send(new UpdateVariantStockCommand(id, variantId, request.OnHand), token);
        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    private async Task<IActionResult> UploadMedia(
        Guid productId,
        IFormFile file,
        ProductMediaType mediaType,
        long maxBytes,
        IReadOnlyList<string> allowedContentTypes,
        CancellationToken cancellationToken)
    {
        var product = await _productRepository.FindById(productId, cancellationToken);
        if (product is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Product not found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Product '{productId}' was not found."
            });
        }

        if (file is null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid media file",
                Status = StatusCodes.Status400BadRequest,
                Detail = "A non-empty file is required."
            });
        }

        if (file.Length > maxBytes)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Media file too large",
                Status = StatusCodes.Status400BadRequest,
                Detail = $"The {mediaType.ToString().ToLowerInvariant()} file exceeds the {maxBytes / 1024 / 1024} MB limit."
            });
        }

        if (!allowedContentTypes.Contains(
                file.ContentType,
                StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Unsupported media type",
                Status = StatusCodes.Status400BadRequest,
                Detail = $"Content type '{file.ContentType}' is not allowed for {mediaType.ToString().ToLowerInvariant()} uploads."
            });
        }

        var fileName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 255)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid media file name",
                Status = StatusCodes.Status400BadRequest,
                Detail = "The file name must contain between 1 and 255 characters."
            });
        }

        await using var content = file.OpenReadStream();
        var storageKey = await _fileStorage.UploadAsync(
            content,
            file.FileName,
            file.ContentType,
            cancellationToken);

        var result = await _sender.Send(
            new CreateProductMediaCommand(
                productId,
                storageKey,
                fileName,
                file.ContentType,
                file.Length,
                mediaType),
            cancellationToken);

        if (result.IsFailure)
        {
            await _fileStorage.DeleteAsync(storageKey, cancellationToken);
            return HandleFailure(result);
        }

        var response = new ProductMediaUploadResponse(
            productId,
            result.Value.Id,
            result.Value.MediaType,
            result.Value.StorageKey,
            result.Value.FileName,
            result.Value.ContentType,
            result.Value.SizeBytes,
            result.Value.DisplayOrder);

        return StatusCode(StatusCodes.Status201Created, response);
    }

    private static IReadOnlyList<Guid> ResolveCategoryIds(
        Guid? categoryId,
        IReadOnlyList<Guid>? categoryIds)
    {
        var resolved = categoryIds?.ToList() ?? new List<Guid>();
        if (categoryId.HasValue)
        {
            resolved.Remove(categoryId.Value);
            resolved.Insert(0, categoryId.Value);
        }

        return resolved.Distinct().ToArray();
    }
}
