using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Commands;

/// <summary>Cancels an order because inventory rejected it. Carries the rejection reason.</summary>
public sealed record SetStockRejectedOrderStatusCommand(Guid OrderId, string? Reason)
    : IRequest<Result<OrderDto>>;
