namespace Order.API.Contracts;

public sealed record CancelOrderRequest(string? Reason = null);
