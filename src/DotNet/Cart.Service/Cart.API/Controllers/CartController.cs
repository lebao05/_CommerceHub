using Cart.Application;
using Cart.Application.Commands;
using Cart.Application.Queries;
using BuildingBlocks.Infrastructure.Responses;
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
    public async Task<IResult> Get(CancellationToken token) =>
        (await sender.Send(new GetCartQuery(CustomerId), token)).ToHttpResult(cart => Results.Ok(cart));

    [HttpPost("items")]
    public async Task<IResult> Add(AddCartItemRequest request, CancellationToken token) =>
        (await sender.Send(new AddCartItemCommand(CustomerId, request.VariantId, request.Quantity), token)).ToHttpResult();

    [HttpPost("items/{variantId:guid}/quantity")]
    public async Task<IResult> SetQuantity(Guid variantId, SetCartQuantityRequest request, CancellationToken token) =>
        (await sender.Send(new SetCartQuantityCommand(CustomerId, variantId, request.Quantity), token)).ToHttpResult();

    [HttpDelete("items/{variantId:guid}")]
    public async Task<IResult> Remove(Guid variantId, CancellationToken token) =>
        (await sender.Send(new RemoveCartItemCommand(CustomerId, variantId), token)).ToHttpResult();

    [HttpDelete]
    public async Task<IResult> Clear(CancellationToken token) =>
        (await sender.Send(new ClearCartCommand(CustomerId), token)).ToHttpResult();
}
