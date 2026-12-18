using BuildingBlocks.Core.Domain;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Abstractions;
using Order.Application.Orders;
using Order.Application.Orders.Queries;
using Order.Domain.Enums;
using Order.Domain.Errors;

namespace Order.Application.Orders.QueryHandlers;

public sealed class OrderQueryHandlers(IOrderRepository orders, IOrderHistoryReader history, IVariantCatalog catalog)
    : IRequestHandler<GetOrdersQuery, Result<ListResultModel<OrderSummaryDto>>>,
      IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>,
      IRequestHandler<GetOrderTrackingQuery, Result<OrderTrackingDto>>,
      IRequestHandler<GetShippingMethodsQuery, Result<IReadOnlyList<ShippingMethodDto>>>,
      IRequestHandler<CalculateOrderTotalsQuery, Result<OrderTotalsDto>>
{
    public async Task<Result<ListResultModel<OrderSummaryDto>>> Handle(GetOrdersQuery request, CancellationToken token)
    {
        var page = Math.Clamp(request.Page, 1, 1_000_000);
        var size = Math.Clamp(request.PageSize, 1, 100);
        var (items, total) = await history.ListAsync(request.CustomerId, page, size, request.Status, token);
        return Result<ListResultModel<OrderSummaryDto>>.Success(new(items, total, page, size));
    }

    public async Task<Result<OrderDto>> Handle(GetOrderByIdQuery request, CancellationToken token)
    {
        var order = await orders.FindByIdAsync(request.OrderId, token);
        return order is null || order.CustomerId != request.CustomerId
            ? Result<OrderDto>.Failure(OrderErrors.NotFound)
            : Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }

    public async Task<Result<OrderTrackingDto>> Handle(GetOrderTrackingQuery request, CancellationToken token)
    {
        var order = await orders.FindByIdAsync(request.OrderId, token);
        if (order is null || order.CustomerId != request.CustomerId)
            return Result<OrderTrackingDto>.Failure(OrderErrors.NotFound);
        var entries = new List<OrderTrackingEntryDto> { new("Submitted", order.PlacedAt, null, null) };
        if (order.ConfirmedAt is { } confirmed) entries.Add(new("Confirmed", confirmed, null, null));
        if (order.ShippedAt is { } shipped) entries.Add(new("Shipped", shipped, null, null));
        if (order.DeliveredAt is { } delivered) entries.Add(new("Delivered", delivered, null, null));
        if (order.CancelledAt is { } cancelled) entries.Add(new("Cancelled", cancelled, null, order.CancelReason));
        return Result<OrderTrackingDto>.Success(new(OrderDtoMapper.ToDto(order), entries.OrderBy(e => e.Timestamp).ToArray()));
    }

    public Task<Result<IReadOnlyList<ShippingMethodDto>>> Handle(GetShippingMethodsQuery request, CancellationToken token) =>
        Task.FromResult(Result<IReadOnlyList<ShippingMethodDto>>.Success(Array.Empty<ShippingMethodDto>()));

    public async Task<Result<OrderTotalsDto>> Handle(CalculateOrderTotalsQuery request, CancellationToken token)
    {
        if (request.Items.Count == 0) return Result<OrderTotalsDto>.Failure(OrderErrors.EmptyOrder);
        if (request.Items.Any(i => i.Quantity <= 0)) return Result<OrderTotalsDto>.Failure(OrderErrors.InvalidLineQuantity);
        if (request.ShippingMethodId is not null) return Result<OrderTotalsDto>.Failure(OrderErrors.InvalidTotals);
        var variants = await catalog.GetVariantsAsync(request.Items.Select(i => i.VariantId).Distinct().ToArray(), token);
        if (request.Items.Any(i => !variants.TryGetValue(i.VariantId, out var v) || v.ProductId != i.ProductId))
            return Result<OrderTotalsDto>.Failure(OrderErrors.VariantUnavailable);
        var subtotal = request.Items.Sum(i => variants[i.VariantId].UnitPrice * i.Quantity);
        return Result<OrderTotalsDto>.Success(new(subtotal, 0, subtotal));
    }
}
