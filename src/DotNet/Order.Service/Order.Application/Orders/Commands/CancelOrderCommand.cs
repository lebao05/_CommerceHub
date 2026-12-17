using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Commands;

/// <summary>Cancels a Pending or Confirmed order owned by the caller.</summary>
public sealed record CancelOrderCommand(Guid OrderId, Guid CustomerId, string? Reason = null)
    : IRequest<Result<OrderDto>>;
