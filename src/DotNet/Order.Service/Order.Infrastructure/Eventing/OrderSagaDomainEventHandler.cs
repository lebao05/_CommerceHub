using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EfCore;
using Cart.Application.IntegrationEvents;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Domain.Events;
using Order.Domain.Enums;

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
            case OrderSubmittedDomainEvent submitted:
                await _eventBus.PublishAsync(
                    new OrderStatusChangedToSubmittedIntegrationEvent(submitted.OrderId, submitted.CustomerId,
                        submitted.CouponCode, submitted.Lines.Select(line => new PromotionOrderLine(
                            line.ProductId, line.UnitPrice, line.Quantity, line.CategoryIds)).ToArray()));
                await _eventBus.PublishAsync(
                    new OrderSubmittedCartIntegrationEvent(
                        submitted.OrderId,
                        submitted.CustomerId,
                        submitted.CartLines.Select(line => line.ProductId).Distinct().ToArray(),
                        submitted.CartLines.Select(line => line.VariantId).Distinct().ToArray()));
                break;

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

            case PaymentStatusChangedDomainEvent { Status: PaymentStatus.Captured } captured:
                await _eventBus.PublishAsync(new PaymentCompletedIntegrationEvent(
                    captured.OrderId, captured.PaymentId, captured.ProviderChargeId, captured.Amount));
                break;

            case PaymentStatusChangedDomainEvent { Status: PaymentStatus.Failed } failed:
                await _eventBus.PublishAsync(new PaymentFailedIntegrationEvent(
                    failed.OrderId, failed.PaymentId, failed.FailureReason ?? "Payment failed."));
                break;
        }
    }
}
