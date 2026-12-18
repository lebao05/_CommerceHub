using BuildingBlocks.Application.EventBus.Abstractions;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Application.Orders.Commands;

namespace Order.Infrastructure.Eventing;

public sealed class OrderPromotionValidatedHandler(IMediator mediator)
    : IIntegrationEventHandler<OrderPromotionValidatedIntegrationEvent>
{
    public Task Handle(OrderPromotionValidatedIntegrationEvent message) => SendAsync(new(
        message.OrderId, message.PromotionId, message.ReservationId, message.DiscountAmount, message.ExpiresAt, null));

    private async Task SendAsync(SetOrderPromotionResultCommand command)
    {
        var result = await mediator.Send(command);
        if (!result.IsSuccess) throw new InvalidOperationException("Could not apply promotion result.");
    }
}

public sealed class OrderPromotionRejectedHandler(IMediator mediator)
    : IIntegrationEventHandler<OrderPromotionRejectedIntegrationEvent>
{
    public async Task Handle(OrderPromotionRejectedIntegrationEvent message)
    {
        var result = await mediator.Send(new SetOrderPromotionResultCommand(
            message.OrderId, null, null, 0, null, message.Reason));
        if (!result.IsSuccess) throw new InvalidOperationException("Could not apply promotion rejection.");
    }
}
