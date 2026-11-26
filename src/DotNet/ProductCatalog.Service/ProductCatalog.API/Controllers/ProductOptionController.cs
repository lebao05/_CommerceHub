using BuildingBlocks.Infrastructure.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Commands;

namespace ProductCatalog.API.Controllers;

[ApiController]
[Route("api/products/{productId:guid}/options")]
[Produces("application/json")]
public sealed class ProductOptionController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ProductOptionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> Create(
        Guid productId,
        CreateProductOptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateProductOptionCommand(productId, request.Name),
            cancellationToken);

        return result.ToHttpResult(optionId => Results.Created(
            $"/api/products/{productId}/options/{optionId}",
            new ProductOptionResponse(optionId, productId, request.Name)));
    }

    [HttpPut("{optionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> Update(
        Guid productId,
        Guid optionId,
        UpdateProductOptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateProductOptionCommand(productId, optionId, request.Name),
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpDelete("{optionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> Delete(
        Guid productId,
        Guid optionId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new DeleteProductOptionCommand(productId, optionId),
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpPost("{optionId:guid}/values")]
    [ProducesResponseType(typeof(ProductOptionValueResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> CreateValue(
        Guid productId,
        Guid optionId,
        CreateProductOptionValueRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateProductOptionValueCommand(productId, optionId, request.Value),
            cancellationToken);

        return result.ToHttpResult(valueId => Results.Created(
            $"/api/products/{productId}/options/{optionId}/values/{valueId}",
            new ProductOptionValueResponse(valueId, optionId, request.Value)));
    }

    [HttpPut("{optionId:guid}/values/{valueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> UpdateValue(
        Guid productId,
        Guid optionId,
        Guid valueId,
        UpdateProductOptionValueRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateProductOptionValueCommand(productId, optionId, valueId, request.Value),
            cancellationToken);

        return result.ToHttpResult();
    }

    [HttpDelete("{optionId:guid}/values/{valueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IResult> DeleteValue(
        Guid productId,
        Guid optionId,
        Guid valueId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new DeleteProductOptionValueCommand(productId, optionId, valueId),
            cancellationToken);

        return result.ToHttpResult();
    }
}

/// <summary>Request body for creating a product option.</summary>
public sealed record CreateProductOptionRequest(string Name);

/// <summary>Request body for updating a product option.</summary>
public sealed record UpdateProductOptionRequest(string Name);

/// <summary>Request body for creating a product option value.</summary>
public sealed record CreateProductOptionValueRequest(string Value);

/// <summary>Request body for updating a product option value.</summary>
public sealed record UpdateProductOptionValueRequest(string Value);

/// <summary>A product option returned by the API.</summary>
public sealed record ProductOptionResponse(Guid Id, Guid ProductId, string Name);

/// <summary>A product option value returned by the API.</summary>
public sealed record ProductOptionValueResponse(Guid Id, Guid ProductOptionId, string Value);
