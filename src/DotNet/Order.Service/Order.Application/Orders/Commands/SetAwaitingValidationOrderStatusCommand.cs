using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Commands;

public sealed record SetAwaitingValidationOrderStatusCommand(Guid OrderId)
    : IRequest<Result<OrderDto>>;