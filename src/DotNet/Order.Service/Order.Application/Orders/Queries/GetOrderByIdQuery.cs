using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Queries;

public sealed record GetOrderByIdQuery(Guid OrderId, Guid CustomerId)
    : IRequest<Result<OrderDto>>;
