using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Application.Orders;

/// <summary>Maps the aggregate to the API-facing DTO shared by the command and query handlers.</summary>
internal static class OrderDtoMapper
{
    public static OrderDto ToDto(OrderEntity order) =>
        new(
            order.Id,
            order.CustomerId,
            order.CustomerPhone,
            order.OrderStatus.ToString(),
            order.Channel.ToString(),
            order.Subtotal,
            order.ShippingFee,
            order.GrandTotal,
            order.PlacedAt,
            order.ConfirmedAt,
            order.ShippedAt,
            order.DeliveredAt,
            order.CancelledAt,
            order.CancelReason,
            order.Notes,
            new OrderAddressDto(
                order.ShippingAddress.RecipientName,
                order.ShippingAddress.Phone,
                order.ShippingAddress.Street,
                order.ShippingAddress.Ward,
                order.ShippingAddress.District,
                order.ShippingAddress.City,
                order.ShippingAddress.PostalCode,
                order.ShippingAddress.Country),
            order.Items
                .Select(item => new OrderItemDto(
                    item.Id,
                    item.ProductId,
                    item.VariantId,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice))
                .ToArray(),
            order.Payment is null
                ? null
                : new OrderPaymentDto(
                    order.Payment.Id,
                    order.Payment.Provider.ToString(),
                    order.Payment.Status.ToString(),
                    order.Payment.Amount,
                    order.Payment.Currency,
                    order.Payment.ProviderChargeId,
                    order.Payment.FailureReason),
            order.Shipments
                .Select(shipment => new OrderShipmentDto(
                    shipment.Id,
                    shipment.Status.ToString(),
                    shipment.Carrier,
                    shipment.ShippedAt,
                    shipment.DeliveredAt,
                    shipment.ShippingFee))
                .ToArray(),
            order.DiscountAmount,
            order.PromotionId);
}
