using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Orders;
using Order.Application.Orders.Commands;

namespace Order.Application.Orders.CommandHandlers;

public sealed class CancelOrderCommandHandler
    : IRequestHandler<CancelOrderCommand, Result<OrderDto>>
{
    public Task<Result<OrderDto>> Handle(CancelOrderCommand request, CancellationToken cancellationToken) =>
        throw new NotImplementedException("CancelOrderCommandHandler is not implemented yet.");
}
