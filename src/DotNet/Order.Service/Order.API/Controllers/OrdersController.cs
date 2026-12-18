using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.API.Contracts;
using Order.Application.Orders;
using Order.Application.Orders.Commands;
using Order.Application.Orders.Queries;

namespace Order.API.Controllers;

[ApiController]
[Route("api/orders")]
[Produces("application/json")]
[Authorize]
public sealed class OrdersController : ApiController
{
    public OrdersController(ISender sender) : base(sender)
    {
    }

    /// <summary>Places an order for the signed-in customer.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        CreateOrderRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var customerId = CurrentCustomerId();

        var result = await _sender.Send(
            new CreateOrderCommandTx(
                customerId,
                request.Channel ?? "Web",
                ToLines(request.Items),
                ToAddress(request.ShippingAddress),
                request.ShippingMethodId,
                request.PaymentMethod,
                request.CustomerPhone,
                request.Notes,
                idempotencyKey ?? request.IdempotencyKey,
                request.CouponCode),
            cancellationToken);

        return result.IsSuccess
            ? Created($"/api/orders/{result.Value.Id}", result.Value)
            : HandleFailure(result);
    }

    /// <summary>The signed-in customer's order history.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? status = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _sender.Send(
            new GetOrdersQuery(CurrentCustomerId(), page, pageSize, status),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>One order, only if it belongs to the signed-in customer.</summary>
    [HttpGet("{orderId:guid}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetOrderByIdQuery(orderId, CurrentCustomerId()),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>Cancels a Pending or Confirmed order.</summary>
    [HttpPost("{orderId:guid}/cancel")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(
        Guid orderId,
        CancelOrderRequest? request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CancelOrderCommand(orderId, CurrentCustomerId(), request?.Reason),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>Tracking history for one order.</summary>
    [HttpGet("{orderId:guid}/track")]
    [ProducesResponseType(typeof(OrderTrackingDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Track(Guid orderId, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetOrderTrackingQuery(orderId, CurrentCustomerId()),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>Shipping methods available at checkout.</summary>
    [HttpGet("shipping-methods")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<ShippingMethodDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ShippingMethods(
        [FromQuery] Guid? addressId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new GetShippingMethodsQuery(addressId),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>Prices a basket without creating an order.</summary>
    [HttpPost("calculate")]
    [ProducesResponseType(typeof(OrderTotalsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CustomProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Calculate(
        CalculateOrderTotalsRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(
            new CalculateOrderTotalsQuery(ToLines(request.Items), request.ShippingMethodId),
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : HandleFailure(result);
    }

    /// <summary>
    /// The customer id from the validated token. Throws only if the token has no subject, which
    /// cannot happen behind <see cref="AuthorizeAttribute"/> with a well-formed issuer token.
    /// </summary>
    private Guid CurrentCustomerId()
    {
        var subject = User.FindFirstValue("sub")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(subject, out var customerId)
            ? customerId
            : throw new InvalidOperationException(
                "The authenticated principal has no Guid subject claim.");
    }

    private static IReadOnlyList<Order.Application.Orders.Commands.OrderLineRequest> ToLines(
        IReadOnlyList<Contracts.OrderLineRequest> items) =>
        items
            .Select(item => new Order.Application.Orders.Commands.OrderLineRequest(
                item.ProductId,
                item.VariantId,
                item.Quantity))
            .ToArray();

    private static Order.Application.Orders.Commands.OrderAddressRequest ToAddress(
        Contracts.OrderAddressRequest address) =>
        new(
            address.RecipientName,
            address.Street,
            address.City,
            address.Country,
            address.Phone,
            address.Ward,
            address.District,
            address.PostalCode);
}
