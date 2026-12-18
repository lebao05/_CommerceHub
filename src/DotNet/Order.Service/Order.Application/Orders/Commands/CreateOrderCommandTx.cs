using BuildingBlocks.Core.CQRS;

namespace Order.Application.Orders.Commands;

/// <summary>
/// Wrapped in a database transaction: the order, its lines and the outbox message that carries
/// OrderStarted to Merchandise must commit or roll back together.
/// </summary>
public sealed record CreateOrderCommandTx(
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
    : CreateOrderCommand(
        CustomerId,
        Channel,
        Items,
        ShippingAddress,
        ShippingMethodId,
        PaymentMethod,
        CustomerPhone,
        Notes,
        IdempotencyKey,
        CouponCode),
      ITxRequest;
