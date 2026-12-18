using BuildingBlocks.Infrastructure.Outbox;
using OrderEntity = Order.Domain.Entities.Order;
using Order.Domain.Enums;
using Order.Domain.Entities;
using Order.Domain.Events;
using Order.Domain.ValueObjects;
using Xunit;

namespace Order.Workflow.Tests;

public sealed class OrderWorkflowTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void RemovedPaymentProvidersCannotBeCreated(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Payment.Create(Guid.NewGuid(), (PaymentProvider)value, 100, "VND"));
    }

    private static OrderEntity CreateOrder()
    {
        var order = OrderEntity.Create(Guid.NewGuid(), Address.Create("Customer", "Street", "City", "VN"), OrderChannel.Web);
        order.AddItem(Guid.NewGuid(), Guid.NewGuid(), "Product", 2, 12.5m);
        return order;
    }

    [Fact]
    public void SubmittedOrderQueuesValidationImmediately()
    {
        var order = CreateOrder();
        order.Submit();
        Assert.Equal(OrderStatus.Submitted, order.OrderStatus);
        var submitted = Assert.Single(order.DomainEvents.OfType<OrderSubmittedDomainEvent>());
        var message = OutboxMessage.FromDomainEvent(submitted);
        Assert.Equal(message.CreatedAt, message.NextAttemptAt);
        var restored = Assert.IsType<OrderSubmittedDomainEvent>(message.DeserializeDomainEvent());
        Assert.Equal(order.Id, restored.OrderId);
        Assert.Equal(OrderStatus.Submitted.ToString(), Assert.Single(
            order.DomainEvents.OfType<OrderStatusChangedDomainEvent>()).Status.ToString());
        Assert.Empty(order.DomainEvents.OfType<OrderStatusChangedToAwaitingValidationDomainEvent>());
    }

    [Fact]
    public void SubmissionCarriesCouponAndTrustedCategorySnapshot()
    {
        var order = CreateOrder();
        var variantId = Assert.Single(order.Items).VariantId;
        var categoryId = Guid.NewGuid();
        order.Submit("SAVE10", new Dictionary<Guid, Guid[]> { [variantId] = [categoryId] });
        var submitted = Assert.Single(order.DomainEvents.OfType<OrderSubmittedDomainEvent>());
        var restored = Assert.IsType<OrderSubmittedDomainEvent>(OutboxMessage.FromDomainEvent(submitted).DeserializeDomainEvent());
        Assert.Equal("SAVE10", restored.CouponCode);
        Assert.Equal(categoryId, Assert.Single(Assert.Single(restored.Lines).CategoryIds));
        Assert.Equal(OrderStatus.Submitted, order.OrderStatus);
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

    [Fact]
    public void DiscountedOrderRequiresPaymentBeforeConfirmation()
    {
        var order = CreateOrder();
        order.ApplyPromotion(Guid.NewGuid(), Guid.NewGuid(), 5, DateTime.UtcNow.AddMinutes(45));
        Assert.Equal(20, order.GrandTotal);
        order.Submit();
        order.MarkAwaitingValidation();
        order.MarkStockConfirmed();
        order.StartPayment();
        Assert.Equal(OrderStatus.AwaitingPayment, order.OrderStatus);
        Assert.Equal(20, order.Payment!.Amount);
        order.CompletePayment("12345");
        Assert.Equal(OrderStatus.Confirmed, order.OrderStatus);
        Assert.Equal(PaymentStatus.Captured, order.Payment.Status);
        Assert.Throws<InvalidOperationException>(() => order.CompletePayment("12345"));
    }

    [Fact]
    public void FailedPaymentCancelsOrder()
    {
        var order = CreateOrder();
        order.MarkAwaitingValidation();
        order.MarkStockConfirmed();
        order.StartPayment();
        order.FailPayment("Customer cancelled payment.");
        Assert.Equal(OrderStatus.Cancelled, order.OrderStatus);
        Assert.Equal(PaymentStatus.Failed, order.Payment!.Status);
    }

    [Fact]
    public void PromotionUsesEligibleCategoriesAndMinimumSubtotal()
    {
        var category = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var rule = new Promotion.Domain.PromotionRule(Guid.NewGuid(), "Shoes", "flash_sale", "percentage",
            20, 500000, 50000, 100, [category], null, now.AddHours(-1), now.AddHours(1), true);
        Promotion.Domain.PromotionLine[] lines =
        [
            new(Guid.NewGuid(), 150000, 2, [category]),
            new(Guid.NewGuid(), 250000, 1, [])
        ];
        Assert.Equal(50000, Promotion.Domain.PromotionRules.Calculate(rule, lines, now));
        Assert.Equal(0, Promotion.Domain.PromotionRules.Calculate(rule, lines, now.AddHours(2)));
        Assert.Equal(0, Promotion.Domain.PromotionRules.Calculate(rule, [lines[0]], now));
    }

    [Fact]
    public void PromotionCanRestrictEligibleProductsAndCategoriesTogether()
    {
        var eligibleProduct = Guid.NewGuid();
        var otherProduct = Guid.NewGuid();
        var category = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var rule = new Promotion.Domain.PromotionRule(Guid.NewGuid(), "Selected product", "coupon",
            "percentage", 10, null, null, null, [category], "SAVE10",
            now.AddHours(-1), now.AddHours(1), true, [eligibleProduct]);
        Promotion.Domain.PromotionLine[] lines =
        [
            new(eligibleProduct, 100000, 1, [category]),
            new(otherProduct, 200000, 1, [category]),
            new(eligibleProduct, 300000, 1, [])
        ];
        Assert.Equal(10000, Promotion.Domain.PromotionRules.Calculate(rule, lines, now));
    }
}
