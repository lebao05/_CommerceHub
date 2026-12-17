using BuildingBlocks.Application.EventBus.Abstractions;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Application.Orders.Commands;

namespace Order.Infrastructure.Eventing;

public sealed class GracePeriodConfirmedIntegrationEventHandler
    : IIntegrationEventHandler<GracePeriodConfirmedIntegrationEvent>
{
    private readonly IMediator _mediator;
    public GracePeriodConfirmedIntegrationEventHandler(IMediator mediator) => _mediator = mediator;

    public async Task Handle(GracePeriodConfirmedIntegrationEvent @event)
    {
        var result = await _mediator.Send(new SetAwaitingValidationOrderStatusCommand(@event.OrderId));
        if (!result.IsSuccess) throw new InvalidOperationException("Could not advance the order to validation.");
    }
}