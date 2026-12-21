using MediatR;
using Order.Application.Abstractions;
using Order.Domain.Entities;

namespace Order.Application.Reviews;

public sealed class ReviewHandlers(IOrderReviewRepository reviews) :
    IRequestHandler<FindReviewableOrderItemQuery, ReviewableOrderItem?>,
    IRequestHandler<HasReviewForItemQuery, bool>,
    IRequestHandler<CreateOrderReviewCommand, OrderReview>,
    IRequestHandler<GetProductReviewsQuery, ProductReviewPage>,
    IRequestHandler<GetCustomerReviewsQuery, CustomerReviewPage>,
    IRequestHandler<GetOwnedOrderReviewQuery, OrderReview?>,
    IRequestHandler<GetOrderReviewMediaQuery, OrderReviewMedia?>,
    IRequestHandler<UpdateOrderReviewCommand, OrderReview?>,
    IRequestHandler<DeleteOrderReviewCommand, IReadOnlyList<string>?>
{
    public Task<ReviewableOrderItem?> Handle(FindReviewableOrderItemQuery request, CancellationToken token) =>
        reviews.FindReviewableItemAsync(request.CustomerId, request.OrderItemId, token);

    public Task<bool> Handle(HasReviewForItemQuery request, CancellationToken token) =>
        reviews.HasReviewForItemAsync(request.OrderItemId, token);

    public Task<OrderReview> Handle(CreateOrderReviewCommand request, CancellationToken token) =>
        reviews.AddAsync(request.Review, token);

    public Task<ProductReviewPage> Handle(GetProductReviewsQuery request, CancellationToken token) =>
        reviews.GetProductReviewsAsync(request.ProductId, request.Page, request.PageSize, token);

    public Task<CustomerReviewPage> Handle(GetCustomerReviewsQuery request, CancellationToken token) =>
        reviews.GetCustomerReviewsAsync(request.CustomerId, request.Page, request.PageSize, token);

    public Task<OrderReview?> Handle(GetOwnedOrderReviewQuery request, CancellationToken token) =>
        reviews.GetOwnedByIdAsync(request.CustomerId, request.ReviewId, token);

    public Task<OrderReviewMedia?> Handle(GetOrderReviewMediaQuery request, CancellationToken token) =>
        reviews.GetMediaAsync(request.ReviewId, request.MediaId, token);

    public async Task<OrderReview?> Handle(UpdateOrderReviewCommand request, CancellationToken token)
    {
        var review = await reviews.GetOwnedByIdAsync(request.CustomerId, request.ReviewId, token);
        if (review is null) return null;
        review.Update(request.Rating, request.Content);
        await reviews.SaveChangesAsync(token);
        return review;
    }

    public async Task<IReadOnlyList<string>?> Handle(DeleteOrderReviewCommand request, CancellationToken token)
    {
        var review = await reviews.GetOwnedByIdAsync(request.CustomerId, request.ReviewId, token);
        if (review is null) return null;
        var storageKeys = review.Media.Select(media => media.StorageKey).ToArray();
        await reviews.DeleteOwnedAsync(request.CustomerId, request.ReviewId, token);
        return storageKeys;
    }
}
