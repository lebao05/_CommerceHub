using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Commands;

/// <summary>
/// Checkout. CustomerId is taken from the authenticated token, never from the body.
/// </summary>
public record CreateOrderCommand(
    Guid CustomerId,
    string Channel,
    IReadOnlyList<OrderLineRequest> Items,
    OrderAddressRequest ShippingAddress,
    string? ShippingMethodId = null,
    string? PaymentMethod = null,
    string? CustomerPhone = null,
    string? Notes = null,
    string? IdempotencyKey = null,
    string? CouponCode = null)
    : IRequest<Result<OrderDto>>;
