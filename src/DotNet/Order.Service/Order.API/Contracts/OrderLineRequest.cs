namespace Order.API.Contracts;

/// <summary>One line of a checkout request: ids and quantity only. Prices are resolved server-side.</summary>
public sealed record OrderLineRequest(
    Guid ProductId,
    Guid VariantId,
    decimal Quantity);
