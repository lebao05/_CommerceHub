namespace Order.Application.Orders;

/// <summary>
/// A line as the client sees it. <see cref="ProductName"/> and <see cref="UnitPrice"/> are the
/// snapshot taken when the line was added, not live catalog values.
/// </summary>
public sealed record OrderItemDto(
    Guid Id,
    Guid ProductId,
    Guid VariantId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice)
{
    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed record OrderAddressDto(
    string RecipientName,
    string? Phone,
    string Street,
    string? Ward,
    string? District,
    string City,
    string? PostalCode,
    string Country);

public sealed record OrderPaymentDto(
    Guid Id,
    string Provider,
    string Status,
    decimal Amount,
    string Currency,
    string? ProviderChargeId,
    string? FailureReason);

public sealed record OrderShipmentDto(
    Guid Id,
    string Status,
    string? Carrier,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    decimal ShippingFee);

/// <summary>Full order representation, returned by create, detail and cancel.</summary>
public sealed record OrderDto(
    Guid Id,
    Guid CustomerId,
    string? CustomerPhone,
    string Status,
    string Channel,
    decimal Subtotal,
    decimal ShippingFee,
    decimal GrandTotal,
    DateTime PlacedAt,
    DateTime? ConfirmedAt,
    DateTime? ShippedAt,
    DateTime? DeliveredAt,
    DateTime? CancelledAt,
    string? CancelReason,
    string? Notes,
    OrderAddressDto ShippingAddress,
    IReadOnlyList<OrderItemDto> Items,
    OrderPaymentDto? Payment,
    IReadOnlyList<OrderShipmentDto> Shipments,
    decimal DiscountAmount,
    Guid? PromotionId);

/// <summary>Row shape for the order list: enough to render a history page without loading lines.</summary>
public sealed record OrderSummaryDto(
    Guid Id,
    string Status,
    decimal GrandTotal,
    int ItemCount,
    DateTime PlacedAt);

/// <summary>Totals preview for the checkout page. No order is created.</summary>
public sealed record OrderTotalsDto(
    decimal Subtotal,
    decimal ShippingFee,
    decimal GrandTotal);

/// <summary>One entry in the tracking history of an order.</summary>
public sealed record OrderTrackingEntryDto(
    string Status,
    DateTime Timestamp,
    string? Location,
    string? Description);

public sealed record OrderTrackingDto(
    OrderDto Order,
    IReadOnlyList<OrderTrackingEntryDto> TrackingHistory);

public sealed record ShippingMethodDto(
    string Id,
    string Name,
    string? Description,
    string EstimatedDays,
    decimal Price);
