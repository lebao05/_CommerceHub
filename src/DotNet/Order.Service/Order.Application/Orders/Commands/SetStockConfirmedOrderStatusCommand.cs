using BuildingBlocks.Core.Domain.Shared;
using MediatR;

namespace Order.Application.Orders.Commands;

/// <summary>Moves an order to StockConfirmed once inventory has reserved every line.</summary>
public sealed record SetStockConfirmedOrderStatusCommand(Guid OrderId)
    : IRequest<Result<OrderDto>>;
