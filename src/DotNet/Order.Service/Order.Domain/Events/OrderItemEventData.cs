namespace Order.Domain.Events;

public sealed record OrderItemEventData(
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice);
