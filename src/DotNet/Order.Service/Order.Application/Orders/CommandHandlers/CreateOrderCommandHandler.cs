using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Abstractions;
using Order.Application.Orders.Commands;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Order.Domain.Errors;
using Order.Domain.ValueObjects;
using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Application.Orders.CommandHandlers;

/// <summary>
/// Checkout snapshots catalog lines and saves a Submitted order with its outbox events.
/// </summary>
public sealed class CreateOrderCommandHandler
    : IRequestHandler<CreateOrderCommand, Result<OrderDto>>,
      IRequestHandler<CreateOrderCommandTx, Result<OrderDto>>
{
    private readonly IOrderRepository _orders;
    private readonly IVariantCatalog _catalog;

    public CreateOrderCommandHandler(IOrderRepository orders, IVariantCatalog catalog)
    {
        _orders = orders;
        _catalog = catalog;
    }

    public async Task<Result<OrderDto>> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0)
        {
            return Result<OrderDto>.Failure(OrderErrors.EmptyOrder);
        }

        if (!Enum.TryParse<OrderChannel>(request.Channel, ignoreCase: true, out var channel))
        {
            return Result<OrderDto>.Failure(OrderErrors.InvalidChannel);
        }

        if (request.PaymentMethod is not null &&
            !string.Equals(request.PaymentMethod.Trim(), "vnpay", StringComparison.OrdinalIgnoreCase))
        {
            return Result<OrderDto>.Failure(OrderErrors.InvalidPaymentMethod);
        }

        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var existing = await _orders.FindByIdempotencyKeyAsync(
                request.IdempotencyKey,
                cancellationToken);

            if (existing is not null)
            {
                if (existing.CustomerId != request.CustomerId)
                    return Result<OrderDto>.Failure(OrderErrors.DuplicateIdempotencyKey);
                return Result<OrderDto>.Success(OrderDtoMapper.ToDto(existing));
            }
        }

        var variantIds = request.Items
            .Select(item => item.VariantId)
            .Distinct()
            .ToArray();

        var variants = await _catalog.GetVariantsAsync(variantIds, cancellationToken);

        var missing = variantIds.Where(id => !variants.ContainsKey(id)).ToArray();
        if (missing.Length > 0)
        {
            return Result<OrderDto>.Failure(OrderErrors.VariantUnavailable);
        }

        var address = Address.Create(
            request.ShippingAddress.RecipientName,
            request.ShippingAddress.Street,
            request.ShippingAddress.City,
            request.ShippingAddress.Country,
            request.ShippingAddress.Phone,
            request.ShippingAddress.Ward,
            request.ShippingAddress.District,
            request.ShippingAddress.PostalCode);

        OrderEntity order;
        try
        {
            order = OrderEntity.Create(
                request.CustomerId,
                address,
                channel,
                request.CustomerPhone,
                request.IdempotencyKey,
                request.Notes);

            foreach (var line in request.Items)
            {
                var variant = variants[line.VariantId];
                order.AddItem(
                    variant.ProductId,
                    variant.VariantId,
                    variant.ProductName,
                    line.Quantity,
                    variant.UnitPrice);
            }

            if (order.GrandTotal <= 0)
                return Result<OrderDto>.Failure(OrderErrors.InvalidTotals);
            order.Submit(request.CouponCode?.Trim(), variants.ToDictionary(
                pair => pair.Key, pair => pair.Value.CategoryIds.ToArray()));
        }
        catch (ArgumentOutOfRangeException)
        {
            return Result<OrderDto>.Failure(OrderErrors.InvalidLineQuantity);
        }

        await _orders.AddAsync(order, cancellationToken);
        await _orders.SaveChangesAsync(cancellationToken);

        return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }

    public Task<Result<OrderDto>> Handle(
        CreateOrderCommandTx request,
        CancellationToken cancellationToken) =>
        Handle((CreateOrderCommand)request, cancellationToken);
}
