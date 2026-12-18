using BuildingBlocks.Application.FileStorage;
using MediatR;
using Merchandise.Application.Queries;
using Merchandise.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Merchandise.API.Controllers;

[ApiController]
[Route("api/catalog/products")]
public sealed class CatalogController(ISender sender, IProductRepository products, IFileStorage files) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken token)
    {
        var result = await sender.Send(new GetProductsQuery(), token);
        return result.IsSuccess ? Ok(result.Value.Where(p => p.Status is "Submitted" or "Active")
            .Select(p => p with { Variants = p.Variants.Where(v => v.IsActive).ToArray() })) : StatusCode(503);
    }
    [HttpGet("{id:guid}/media/{mediaId:guid}")]
    public async Task<IActionResult> Media(Guid id, Guid mediaId, CancellationToken token)
    {
        var product = await products.GetByIdWithOptionsAsync(id, token);
        if (product is null || product.Status is not (Merchandise.Domain.Enums.ProductStatus.Submitted or Merchandise.Domain.Enums.ProductStatus.Active))
            return NotFound();
        var media = product.Media.FirstOrDefault(m => m.Id == mediaId);
        if (media is null) return NotFound();
        var stream = await files.OpenReadAsync(media.StorageKey, token);
        return stream is null ? NotFound() : File(stream, media.ContentType, enableRangeProcessing: true);
    }
}
