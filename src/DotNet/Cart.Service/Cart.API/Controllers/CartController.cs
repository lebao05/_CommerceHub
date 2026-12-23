using Cart.Application;
using Cart.Application.Commands;
using Cart.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cart.API.Controllers;

public sealed record AddCartItemRequest(Guid VariantId, int Quantity);
public sealed record SetCartQuantityRequest(int Quantity);

[ApiController]
[Authorize(Policy = "customer")]
[Route("api/cart")]
public sealed class CartController(ISender sender) : ControllerBase
{
    private Guid CustomerId => Guid.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken token) => Ok(await sender.Send(new GetCartQuery(CustomerId), token));

    [HttpPost("items")]
    public async Task<IActionResult> Add(AddCartItemRequest request, CancellationToken token)
    {
        var result = await sender.Send(new AddCartItemCommand(CustomerId, request.VariantId, request.Quantity), token);
        return ChangeResult(result);
    }

    [HttpPost("items/{variantId:guid}/quantity")]
    public async Task<IActionResult> SetQuantity(Guid variantId, SetCartQuantityRequest request, CancellationToken token) =>
        ChangeResult(await sender.Send(new SetCartQuantityCommand(CustomerId, variantId, request.Quantity), token));

    [HttpDelete("items/{variantId:guid}")]
    public async Task<IActionResult> Remove(Guid variantId, CancellationToken token) =>
        ChangeResult(await sender.Send(new RemoveCartItemCommand(CustomerId, variantId), token));

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken token) =>
        ChangeResult(await sender.Send(new ClearCartCommand(CustomerId), token));

    private IActionResult ChangeResult(CartChange result) => result.Status switch
    {
        CartChangeStatus.Success => NoContent(),
        CartChangeStatus.InvalidInput => BadRequest(new { error = "Invalid variant, quantity, or cart size." }),
        CartChangeStatus.VariantUnavailable => NotFound(new { error = "Variant unavailable." }),
        CartChangeStatus.InsufficientStock => Conflict(new { error = "Insufficient stock." }),
        CartChangeStatus.ItemNotFound => NotFound(new { error = "Cart item not found." }),
        _ => Conflict(new { error = "Cart changed concurrently. Retry the request." })
    };
}
