using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Domain.Events;

namespace Order.Infrastructure.Eventing;

public sealed class OrderDomainEventIntegrationHandler : INotificationHandler<EventWrapper>
{
    private readonly IEventBus _eventBus;

    public OrderDomainEventIntegrationHandler(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public Task Handle(EventWrapper notification, CancellationToken cancellationToken)
    {
        return notification.Event switch
        {
            OrderStartedDomainEvent started => _eventBus.PublishAsync(
                new OrderStartedIntegrationEvent(
                    started.OrderId,
                    started.CustomerId,
                    started.Channel.ToString(),
                    started.PlacedAt)),
            OrderStatusChangedDomainEvent changed => _eventBus.PublishAsync(
                new OrderStatusChangedIntegrationEvent(
                    changed.OrderId,
                    changed.CustomerId,
                    changed.Status.ToString(),
                    changed.GrandTotal,
                    changed.Items
                        .Select(item => new OrderItemIntegrationData(
                            item.ProductId,
                            item.VariantId,
                            item.ProductName,
                            item.Quantity,
                            item.UnitPrice))
                        .ToArray(),
                    changed.CancelReason,
                    changed.OccurredAt)),
            PaymentStatusChangedDomainEvent changed => _eventBus.PublishAsync(
                new PaymentStatusChangedIntegrationEvent(
                    changed.PaymentId,
                    changed.OrderId,
                    changed.Provider.ToString(),
                    changed.Status.ToString(),
                    changed.Amount,
                    changed.Currency,
                    changed.ProviderChargeId,
                    changed.FailureReason,
                    changed.OccurredAt)),
            ShipmentStatusChangedDomainEvent changed => _eventBus.PublishAsync(
                new ShipmentStatusChangedIntegrationEvent(
                    changed.ShipmentId,
                    changed.OrderId,
                    changed.Status.ToString(),
                    changed.Carrier,
                    changed.ShippedAt,
                    changed.DeliveredAt,
                    changed.ShippingFee,
                    changed.OccurredAt)),
            _ => throw new NotSupportedException(
                $"No integration event mapping exists for domain event '{notification.Event.GetType().FullName}'.")
        };
    }
}
