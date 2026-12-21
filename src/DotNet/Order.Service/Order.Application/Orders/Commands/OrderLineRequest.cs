namespace Order.Application.Orders.Commands;

/// <summary>
/// One line of a checkout request. Only ids and a quantity come from the client: the product name
/// and the unit price are resolved server-side and snapshotted onto the order.
/// </summary>
public sealed record OrderLineRequest(
    Guid ProductId,
    Guid VariantId,
    decimal Quantity);
