using BuildingBlocks.Application.EventBus.Abstractions;

namespace Promotion.Infrastructure;

public sealed class SubmittedOrderHandler(PromotionWorkflow workflow)
    : IIntegrationEventHandler<OrderStatusChangedToSubmittedIntegrationEvent>
{
    public Task Handle(OrderStatusChangedToSubmittedIntegrationEvent message) =>
        workflow.SubmittedAsync(message, CancellationToken.None);
}

public sealed class CancelledOrderHandler(PromotionWorkflow workflow)
    : IIntegrationEventHandler<OrderCancelledIntegrationEvent>
{
    public Task Handle(OrderCancelledIntegrationEvent message) => workflow.SettleAsync(message.OrderId, false, CancellationToken.None);
}

public sealed class PaidOrderHandler(PromotionWorkflow workflow)
    : IIntegrationEventHandler<PaymentCompletedIntegrationEvent>
{
    public Task Handle(PaymentCompletedIntegrationEvent message) => workflow.SettleAsync(message.OrderId, true, CancellationToken.None);
}
