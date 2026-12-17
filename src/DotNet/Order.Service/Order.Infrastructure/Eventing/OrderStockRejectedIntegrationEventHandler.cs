using BuildingBlocks.Application.EventBus.Abstractions;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Application.Orders.Commands;

namespace Order.Infrastructure.Eventing;

/// <summary>
/// Inbound stock result from the inventory owner: at least one line could not be reserved, so the
/// order is cancelled (compensation).
/// </summary>
public sealed class OrderStockRejectedIntegrationEventHandler
    : IIntegrationEventHandler<OrderStockRejectedIntegrationEvent>
{
    private readonly IMediator _mediator;

    public OrderStockRejectedIntegrationEventHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Handle(OrderStockRejectedIntegrationEvent @event)
    {
        var result = await _mediator.Send(new SetStockRejectedOrderStatusCommand(@event.OrderId, @event.Reason));
        if (!result.IsSuccess) throw new InvalidOperationException("Could not cancel rejected order.");
    }
}
