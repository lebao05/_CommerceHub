namespace Order.Application.IntegrationEvents;

/// <summary>
/// A line snapshot carried inside integration events. Not an event itself, so it does not derive
/// from <c>IntegrationEvent</c>.
/// </summary>
public sealed record OrderItemIntegrationData(
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice);
