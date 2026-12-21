using Order.Domain.Entities;
using Order.Application.Reviews;

namespace Order.Application.Abstractions;

public interface IOrderReviewRepository
{
    Task<ReviewableOrderItem?> FindReviewableItemAsync(Guid customerId, Guid orderItemId, CancellationToken cancellationToken);
    Task<bool> HasReviewForItemAsync(Guid orderItemId, CancellationToken cancellationToken);
    Task<OrderReview> AddAsync(OrderReview review, CancellationToken cancellationToken);
    Task<ProductReviewPage> GetProductReviewsAsync(Guid productId, int page, int pageSize, CancellationToken cancellationToken);
    Task<CustomerReviewPage> GetCustomerReviewsAsync(Guid customerId, int page, int pageSize, CancellationToken cancellationToken);
    Task<OrderReview?> GetOwnedByIdAsync(Guid customerId, Guid reviewId, CancellationToken cancellationToken);
    Task<OrderReviewMedia?> GetMediaAsync(Guid reviewId, Guid mediaId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<string>?> DeleteOwnedAsync(Guid customerId, Guid reviewId, CancellationToken cancellationToken);
}
