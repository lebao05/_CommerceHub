using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Abstractions;
using Order.Application.Orders.Commands;
using Order.Domain.Errors;
using Order.Domain.Enums;

namespace Order.Application.Orders.CommandHandlers;

/// <summary>
/// Status transitions driven by inbound stock results. Each handler loads the aggregate, applies
/// one transition, and saves: the save writes the aggregate's domain events to the outbox, and
/// OutboxProcessor publishes them afterwards.
/// </summary>
public sealed class OrderStockCommandHandler
    : IRequestHandler<SetStockConfirmedOrderStatusCommand, Result<OrderDto>>,
      IRequestHandler<SetStockRejectedOrderStatusCommand, Result<OrderDto>>
{
    private readonly IOrderRepository _orders;

    public OrderStockCommandHandler(IOrderRepository orders)
    {
        _orders = orders;
    }

    public async Task<Result<OrderDto>> Handle(
        SetStockConfirmedOrderStatusCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _orders.FindByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result<OrderDto>.Failure(OrderErrors.NotFound);
        }

        if (order.OrderStatus != OrderStatus.AwaitingValidation)
            return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));

        try
        {
            order.MarkStockConfirmed();
            if (order.PromotionExpiresAt <= DateTime.UtcNow.AddMinutes(16))
                order.Cancel("Promotion reservation expired before payment.");
            else
                order.StartPayment();
        }
        catch (InvalidOperationException)
        {
            return Result<OrderDto>.Failure(OrderErrors.InvalidStatusTransition);
        }

        await _orders.SaveChangesAsync(cancellationToken);
        return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }

    public async Task<Result<OrderDto>> Handle(
        SetStockRejectedOrderStatusCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _orders.FindByIdAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return Result<OrderDto>.Failure(OrderErrors.NotFound);
        }

        if (order.OrderStatus != OrderStatus.AwaitingValidation)
            return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));

        try
        {
            order.Cancel(request.Reason ?? OrderErrors.StockRejected.Message);
        }
        catch (InvalidOperationException)
        {
            return Result<OrderDto>.Failure(OrderErrors.InvalidStatusTransition);
        }

        await _orders.SaveChangesAsync(cancellationToken);
        return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }
}
