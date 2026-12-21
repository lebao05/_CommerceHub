namespace Order.API.Contracts;

/// <summary>
/// Body of <c>POST /api/orders</c>. The customer comes from the token, so there is no customer id
/// here; <see cref="IdempotencyKey"/> can also be sent as the <c>Idempotency-Key</c> header.
/// </summary>
public sealed record CreateOrderRequest(
    IReadOnlyList<OrderLineRequest> Items,
    OrderAddressRequest ShippingAddress,
    string? Channel = null,
    string? ShippingMethodId = null,
    string? PaymentMethod = null,
    string? CustomerPhone = null,
    string? Notes = null,
    string? IdempotencyKey = null,
    string? CouponCode = null);
