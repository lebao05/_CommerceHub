using BuildingBlocks.Application.EventBus.Abstractions;
using BuildingBlocks.Infrastructure.EfCore;
using MediatR;
using Order.Application.IntegrationEvents;
using Order.Domain.Events;

namespace Order.Infrastructure.Eventing;

// The outbox releases the submitted event after its scheduled time.
public sealed class GracePeriodManagerService : INotificationHandler<EventWrapper>
{
    private readonly IEventBus _bus;
    public GracePeriodManagerService(IEventBus bus) => _bus = bus;

    public Task Handle(EventWrapper notification, CancellationToken cancellationToken) =>
        notification.Event is OrderSubmittedDomainEvent submitted
            ? _bus.PublishAsync(new GracePeriodConfirmedIntegrationEvent(submitted.OrderId))
            : Task.CompletedTask;
}