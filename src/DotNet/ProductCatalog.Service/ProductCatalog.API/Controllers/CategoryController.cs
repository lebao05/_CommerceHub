using BuildingBlocks.Infrastructure.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Commands;
using ProductCatalog.Application.Queries;

namespace ProductCatalog.API.Controllers;

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public sealed class CategoryController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<IResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
        return result.ToHttpResult();
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> Create(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateCategoryCommandTx(
                request.Name,
                request.ParentId,
                request.Description,
                request.IsActive),
            cancellationToken);

        return result.ToHttpResult(categoryId =>
            Results.Created($"/api/categories/{categoryId}", new { id = categoryId }));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> Update(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateCategoryCommandTx(
                id,
                request.Name,
                request.Description,
                request.IsActive),
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteCategoryCommandTx(id), cancellationToken);
        return result.ToHttpResult();
    }
}

/// <summary>Request body for creating a category.</summary>
public sealed record CreateCategoryRequest(
    string Name,
    Guid? ParentId,
    string? Description,
    bool IsActive = true);

/// <summary>Request body for updating a category.</summary>
public sealed record UpdateCategoryRequest(
    string Name,
    string? Description,
    bool IsActive);
