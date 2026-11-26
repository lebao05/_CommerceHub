using BuildingBlocks.Infrastructure.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Commands;

namespace ProductCatalog.API.Controllers;

[ApiController]
[Route("api/products")]
[Produces("application/json")]
public sealed class ProductController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> Create(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateProductCommandTx(
                request.Name,
                request.Slug,
                request.CategoryId,
                request.Description),
            cancellationToken);

        return result.ToHttpResult(productId =>
            Results.Created($"/api/products/{productId}", new { id = productId }));
    }
}

/// <summary>Request body for creating a product.</summary>
public sealed record CreateProductRequest(
    string Name,
    string Slug,
    Guid CategoryId,
    string? Description = null);
