using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Orders.Commands;

namespace Order.Application.Orders.Queries;

public sealed record CalculateOrderTotalsQuery(
    IReadOnlyList<OrderLineRequest> Items,
    string? ShippingMethodId = null)
    : IRequest<Result<OrderTotalsDto>>;
