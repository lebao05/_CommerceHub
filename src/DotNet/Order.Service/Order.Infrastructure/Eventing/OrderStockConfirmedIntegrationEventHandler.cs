using BuildingBlocks.Application.EventBus.Abstractions;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Application.Orders.Commands;

namespace Order.Infrastructure.Eventing;

/// <summary>
/// Inbound stock result from the inventory owner: stock was reserved for every line. Turns into a
/// command on the order aggregate, which raises the matching domain events; the outbox then
/// publishes them.
/// </summary>
public sealed class OrderStockConfirmedIntegrationEventHandler
    : IIntegrationEventHandler<OrderStockConfirmedIntegrationEvent>
{
    private readonly IMediator _mediator;

    public OrderStockConfirmedIntegrationEventHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Handle(OrderStockConfirmedIntegrationEvent @event)
    {
        var result = await _mediator.Send(new SetStockConfirmedOrderStatusCommand(@event.OrderId));
        if (!result.IsSuccess) throw new InvalidOperationException("Could not confirm order stock.");
    }
}
