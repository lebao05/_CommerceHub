using BuildingBlocks.Application.EventBus.Events;
using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Merchandise.Application.IntegrationEvents;

namespace Merchandise.Infrastructure.Eventing;

public sealed class StockResultOutboxHandler : INotificationHandler<EventWrapper>
{
    private readonly IEventBus _bus;
    public StockResultOutboxHandler(IEventBus bus) => _bus = bus;

    public Task Handle(EventWrapper notification, CancellationToken cancellationToken)
    {
        if (notification.Event is not StockCheckedDomainEvent result) return Task.CompletedTask;
        IntegrationEvent message = result.Confirmed
            ? new OrderStockConfirmedIntegrationEvent(result.OrderId)
            : new OrderStockRejectedIntegrationEvent(result.OrderId, result.Reason);
        return _bus.PublishAsync(message);
    }
}
