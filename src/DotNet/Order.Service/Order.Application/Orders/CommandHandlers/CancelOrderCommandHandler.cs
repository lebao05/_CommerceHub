using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Abstractions;
using Order.Application.Orders.Commands;
using Order.Domain.Enums;
using Order.Domain.Errors;

namespace Order.Application.Orders.CommandHandlers;

public sealed class CancelOrderCommandHandler(IOrderRepository orders)
    : IRequestHandler<CancelOrderCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(CancelOrderCommand request, CancellationToken token)
    {
        var order = await orders.FindByIdAsync(request.OrderId, token);
        if (order is null || order.CustomerId != request.CustomerId)
            return Result<OrderDto>.Failure(OrderErrors.NotFound);
        if (order.OrderStatus == OrderStatus.Cancelled)
            return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
        // Once payment starts, cancellation requires provider reconciliation or a refund.
        if (order.OrderStatus is not (OrderStatus.Submitted or OrderStatus.AwaitingValidation))
            return Result<OrderDto>.Failure(OrderErrors.InvalidStatusTransition);
        var reason = request.Reason?.Trim();
        order.Cancel(string.IsNullOrEmpty(reason) ? "Cancelled by customer." : reason[..Math.Min(reason.Length, 128)]);
        await orders.SaveChangesAsync(token);
        return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }
}
