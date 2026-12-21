using MediatR;
using Order.Domain.Entities;

namespace Order.Application.Reviews;

public sealed record FindReviewableOrderItemQuery(Guid CustomerId, Guid OrderItemId)
    : IRequest<ReviewableOrderItem?>;

public sealed record HasReviewForItemQuery(Guid OrderItemId) : IRequest<bool>;

public sealed record CreateOrderReviewCommand(OrderReview Review) : IRequest<OrderReview>;

public sealed record GetProductReviewsQuery(Guid ProductId, int Page, int PageSize)
    : IRequest<ProductReviewPage>;

public sealed record GetCustomerReviewsQuery(Guid CustomerId, int Page, int PageSize)
    : IRequest<CustomerReviewPage>;

public sealed record GetOwnedOrderReviewQuery(Guid CustomerId, Guid ReviewId) : IRequest<OrderReview?>;

public sealed record GetOrderReviewMediaQuery(Guid ReviewId, Guid MediaId) : IRequest<OrderReviewMedia?>;

public sealed record UpdateOrderReviewCommand(Guid CustomerId, Guid ReviewId, int Rating, string Content)
    : IRequest<OrderReview?>;

public sealed record DeleteOrderReviewCommand(Guid CustomerId, Guid ReviewId)
    : IRequest<IReadOnlyList<string>?>;
