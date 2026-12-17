using BuildingBlocks.Infrastructure.Outbox;
using OrderEntity = Order.Domain.Entities.Order;
using Order.Domain.Enums;
using Order.Domain.Events;
using Order.Domain.ValueObjects;
using Xunit;

namespace Order.Workflow.Tests;

public sealed class OrderWorkflowTests
{
    private static OrderEntity CreateOrder()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), Address.Create("Customer", "Street", "City", "VN"), OrderChannel.Web);
        order.AddItem(Guid.NewGuid(), Guid.NewGuid(), "Product", 2, 12.5m);
        return order;
    }

    [Fact]
    public void SubmittedOrderWaitsBeforeValidation()
    {
        var order = CreateOrder();
        var due = DateTime.UtcNow.AddSeconds(30);
        order.ScheduleValidation(due);
        Assert.Equal(OrderStatus.Submitted, order.OrderStatus);
        var submitted = Assert.Single(order.DomainEvents.OfType<OrderSubmittedDomainEvent>());
        var message = OutboxMessage.FromDomainEvent(submitted);
        Assert.Equal(due, message.NextAttemptAt);
        var restored = Assert.IsType<OrderSubmittedDomainEvent>(message.DeserializeDomainEvent());
        Assert.Equal(order.Id, restored.OrderId);
        Assert.Equal(due, restored.DueAt);
        Assert.Empty(order.DomainEvents.OfType<OrderStatusChangedToAwaitingValidationDomainEvent>());
    }

    [Fact]
    public void ValidationSnapshotsLinesAndAllowsStockConfirmation()
    {
        var order = CreateOrder();
        order.MarkAwaitingValidation();
        var validation = Assert.Single(order.DomainEvents.OfType<OrderStatusChangedToAwaitingValidationDomainEvent>());
        var restored = Assert.IsType<OrderStatusChangedToAwaitingValidationDomainEvent>(
            OutboxMessage.FromDomainEvent(validation).DeserializeDomainEvent());
        Assert.Equal(2, Assert.Single(restored.OrderItems).Quantity);
        order.MarkStockConfirmed();
        Assert.Equal(OrderStatus.StockConfirmed, order.OrderStatus);
        Assert.Single(order.DomainEvents.OfType<OrderStatusChangedToStockConfirmedDomainEvent>());
    }

    [Fact]
    public void StockRejectionCancelsAndPreservesReason()
    {
        var order = CreateOrder();
        order.MarkAwaitingValidation();
        order.Cancel("Stock unavailable.");
        Assert.Equal(OrderStatus.Cancelled, order.OrderStatus);
        Assert.Equal("Stock unavailable.", Assert.Single(order.DomainEvents.OfType<OrderCancelledDomainEvent>()).Reason);
        Assert.Throws<InvalidOperationException>(() => order.MarkStockConfirmed());
    }
}