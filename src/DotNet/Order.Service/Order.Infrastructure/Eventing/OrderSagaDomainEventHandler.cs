using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Domain.Events;

namespace Order.Infrastructure.Eventing;

/// <summary>
/// Drives the checkout saga from the order's own domain events:
/// <list type="bullet">
/// <item><see cref="OrderStatusChangedToAwaitingValidationDomainEvent"/>: tell inventory to check stock.</item>
/// <item><see cref="OrderStatusChangedToStockConfirmedDomainEvent"/>: announce that stock is reserved.</item>
/// <item><see cref="OrderCancelledDomainEvent"/>: announce the cancellation so reservations can be released.</item>
/// </list>
/// The handlers are invoked by the outbox publisher (or the transaction behavior), after the state
/// change has already been committed, so each one just publishes an integration event.
/// </summary>
public sealed class OrderSagaDomainEventHandler
    : INotificationHandler<EventWrapper>
{
    private readonly IEventBus _eventBus;

    public OrderSagaDomainEventHandler(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public async Task Handle(EventWrapper notification, CancellationToken cancellationToken)
    {
        switch (notification.Event)
        {
            case OrderStatusChangedToAwaitingValidationDomainEvent awaitingValidation:
                await _eventBus.PublishAsync(
                    new OrderStatusChangedToAwaitingValidationIntegrationEvent(
                        awaitingValidation.OrderId,
                        awaitingValidation.OrderItems
                            .Select(item => new OrderItemIntegrationData(
                                item.ProductId,
                                item.VariantId,
                                item.ProductName,
                                item.Quantity,
                                item.UnitPrice))
                            .ToArray()));
                break;

            case OrderStatusChangedToStockConfirmedDomainEvent stockConfirmed:
                await _eventBus.PublishAsync(
                    new OrderStatusChangedToStockConfirmedIntegrationEvent(
                        stockConfirmed.OrderId));
                break;

            case OrderCancelledDomainEvent cancelled:
                await _eventBus.PublishAsync(
                    new OrderCancelledIntegrationEvent(cancelled.OrderId, cancelled.Reason));
                break;
        }
    }
}
