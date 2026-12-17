namespace Order.API.Contracts;

public sealed record CalculateOrderTotalsRequest(
    IReadOnlyList<OrderLineRequest> Items,
    string? ShippingMethodId = null);
