using BuildingBlocks.Core.Domain;
using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Orders;
using Order.Application.Orders.Queries;

namespace Order.Application.Orders.QueryHandlers;

/// <summary>
/// Handles the order read models. Intentionally unimplemented: projections are added once the
/// persistence layer is in place.
/// </summary>
public sealed class OrderQueryHandlers
    : IRequestHandler<GetOrdersQuery, Result<ListResultModel<OrderSummaryDto>>>,
      IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>,
      IRequestHandler<GetOrderTrackingQuery, Result<OrderTrackingDto>>,
      IRequestHandler<GetShippingMethodsQuery, Result<IReadOnlyList<ShippingMethodDto>>>,
      IRequestHandler<CalculateOrderTotalsQuery, Result<OrderTotalsDto>>
{
    public Task<Result<ListResultModel<OrderSummaryDto>>> Handle(
        GetOrdersQuery request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException("GetOrdersQuery is not implemented yet.");

    public Task<Result<OrderDto>> Handle(
        GetOrderByIdQuery request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException("GetOrderByIdQuery is not implemented yet.");

    public Task<Result<OrderTrackingDto>> Handle(
        GetOrderTrackingQuery request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException("GetOrderTrackingQuery is not implemented yet.");

    public Task<Result<IReadOnlyList<ShippingMethodDto>>> Handle(
        GetShippingMethodsQuery request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException("GetShippingMethodsQuery is not implemented yet.");

    public Task<Result<OrderTotalsDto>> Handle(
        CalculateOrderTotalsQuery request,
        CancellationToken cancellationToken) =>
        throw new NotImplementedException("CalculateOrderTotalsQuery is not implemented yet.");
}
