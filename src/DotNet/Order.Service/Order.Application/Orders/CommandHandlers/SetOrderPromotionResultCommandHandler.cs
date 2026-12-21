using BuildingBlocks.Core.Domain.Shared;
using MediatR;
using Order.Application.Abstractions;
using Order.Application.Orders.Commands;
using Order.Domain.Enums;
using Order.Domain.Errors;

namespace Order.Application.Orders.CommandHandlers;

public sealed class SetOrderPromotionResultCommandHandler(IOrderRepository orders)
    : IRequestHandler<SetOrderPromotionResultCommand, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(SetOrderPromotionResultCommand request, CancellationToken token)
    {
        var order = await orders.FindByIdAsync(request.OrderId, token);
        if (order is null) return Result<OrderDto>.Failure(OrderErrors.NotFound);
        if (order.OrderStatus != OrderStatus.Submitted)
            return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
        if (request.RejectionReason is not null)
            order.Cancel(request.RejectionReason[..Math.Min(request.RejectionReason.Length, 128)]);
        else if (request.DiscountAmount >= order.GrandTotal)
            order.Cancel("Promotion leaves no payable amount.");
        else if (request.ExpiresAt is DateTime expires && expires <= DateTime.UtcNow.AddMinutes(16))
            order.Cancel("Promotion reservation expired.");
        else
        {
            if (request.ReservationId is Guid reservation && request.PromotionId is Guid promotion &&
                request.ExpiresAt is DateTime expiry)
                order.ApplyPromotion(promotion, reservation, request.DiscountAmount, expiry);
            else if (request.DiscountAmount != 0 || request.ReservationId is not null || request.PromotionId is not null)
                throw new InvalidOperationException("Invalid promotion result.");
            order.MarkAwaitingValidation();
        }
        await orders.SaveChangesAsync(token);
        return Result<OrderDto>.Success(OrderDtoMapper.ToDto(order));
    }
}
