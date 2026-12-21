using Order.Domain.Entities;

namespace Order.Application.Reviews;

public sealed record ReviewableOrderItem(Guid OrderId, Guid OrderItemId, Guid ProductId);

public sealed record ProductReviewPage(
    IReadOnlyList<OrderReview> Items,
    int TotalCount,
    double? AverageRating);

public sealed record CustomerReviewPage(
    IReadOnlyList<OrderReview> Items,
    int TotalCount);
