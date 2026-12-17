using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Abstractions;
using Order.Application.Orders.Commands;
using Order.Domain.Enums;
using Order.Domain.Errors;

namespace Order.Application.Orders.CommandHandlers;

public sealed class SetAwaitingValidationOrderStatusCommandHandler
    : IRequestHandler<SetAwaitingValidationOrderStatusCommand, Result<OrderDto>>
{
    private readonly IOrderRepository _orders;
    public SetAwaitingValidationOrderStatusCommandHandler(IOrderRepository orders) => _orders = orders;

    public async Task<Result<OrderDto>> Handle(SetAwaitingValidationOrderStatusCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _orders.FindByIdAsync(request.OrderId, cancellationToken);
        if (order is null) return Result<OrderDto>.Failure(OrderErrors.NotFound);
        if (order.OrderStatus != OrderStatus.Submitted)
            return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
        order.MarkAwaitingValidation();
        await _orders.SaveChangesAsync(cancellationToken);
        return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }
}