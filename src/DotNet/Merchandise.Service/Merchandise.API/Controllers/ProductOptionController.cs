using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Merchandise.Application.Commands;
using Merchandise.API.Contracts;

namespace Merchandise.API.Controllers;

[ApiController]
[Authorize(Policy = "catalog-write")]
[Route("api/products/{productId:guid}/options")]
[Produces("application/json")]
public sealed class ProductOptionController : ApiController
{
    public ProductOptionController(ISender sender) : base(sender)
    {
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductOptionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        Guid productId,
        CreateProductOptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateProductOptionCommand(productId, request.Name,
                request.Values?.Select(value => value is null
                    ? new ProductOptionValueInput("", null)
                    : new ProductOptionValueInput(value.Value, value.Price)).ToArray(),
                request.ExistingVariantsValue),
            cancellationToken);

        return result.IsSuccess
            ? Created(
                $"/api/products/{productId}/options/{result.Value}",
                new ProductOptionResponse(result.Value, productId, request.Name))
            : HandleFailure(result);
    }

    [HttpPut("{optionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        Guid productId,
        Guid optionId,
        UpdateProductOptionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateProductOptionCommand(productId, optionId, request.Name),
            cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpDelete("{optionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        Guid productId,
        Guid optionId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new DeleteProductOptionCommand(productId, optionId),
            cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpPost("{optionId:guid}/values")]
    [ProducesResponseType(typeof(ProductOptionValueResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateValue(
        Guid productId,
        Guid optionId,
        CreateProductOptionValueRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CreateProductOptionValueCommand(productId, optionId, request.Value, request.Price),
            cancellationToken);

        return result.IsSuccess
            ? Created(
                $"/api/products/{productId}/options/{optionId}/values/{result.Value}",
            new ProductOptionValueResponse(result.Value, optionId, request.Value, request.Price))
            : HandleFailure(result);
    }

    [HttpPut("{optionId:guid}/values/{valueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateValue(
        Guid productId,
        Guid optionId,
        Guid valueId,
        UpdateProductOptionValueRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new UpdateProductOptionValueCommand(productId, optionId, valueId, request.Value, request.Price),
            cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }

    [HttpDelete("{optionId:guid}/values/{valueId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteValue(
        Guid productId,
        Guid optionId,
        Guid valueId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new DeleteProductOptionValueCommand(productId, optionId, valueId),
            cancellationToken);

        return result.IsSuccess ? NoContent() : HandleFailure(result);
    }
}
