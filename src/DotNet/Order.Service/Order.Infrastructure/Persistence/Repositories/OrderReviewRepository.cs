using Microsoft.EntityFrameworkCore;
using Order.Application.Abstractions;
using Order.Application.Reviews;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Infrastructure.Persistence.Repositories;

public sealed class OrderReviewRepository(OrderDbContext db) : IOrderReviewRepository
{
    public Task<ReviewableOrderItem?> FindReviewableItemAsync(Guid customerId, Guid orderItemId,
        CancellationToken cancellationToken) =>
        (from item in db.OrderItems.AsNoTracking()
         join order in db.Orders.AsNoTracking() on item.OrderId equals order.Id
         where item.Id == orderItemId && order.CustomerId == customerId && order.OrderStatus == OrderStatus.Completed
         select new ReviewableOrderItem(order.Id, item.Id, item.ProductId))
        .SingleOrDefaultAsync(cancellationToken);

    public Task<bool> HasReviewForItemAsync(Guid orderItemId, CancellationToken cancellationToken) =>
        db.Reviews.AnyAsync(review => review.OrderItemId == orderItemId, cancellationToken);

    public async Task<OrderReview> AddAsync(OrderReview review, CancellationToken cancellationToken)
    {
        db.Reviews.Add(review);
        await db.SaveChangesAsync(cancellationToken);
        return review;
    }

    public async Task<ProductReviewPage> GetProductReviewsAsync(Guid productId, int page, int pageSize,
        CancellationToken cancellationToken)
    {
        var query = db.Reviews.AsNoTracking().Where(review => review.ProductId == productId);
        var total = await query.CountAsync(cancellationToken);
        var average = total == 0 ? null : (double?)await query.AverageAsync(review => review.Rating, cancellationToken);
        var items = await query.Include(review => review.Media)
            .OrderByDescending(review => review.Created)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new ProductReviewPage(items, total, average);
    }

    public async Task<CustomerReviewPage> GetCustomerReviewsAsync(Guid customerId, int page, int pageSize,
        CancellationToken cancellationToken)
    {
        var query = db.Reviews.AsNoTracking().Where(review => review.CustomerId == customerId);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Include(review => review.Media)
            .OrderByDescending(review => review.Created)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new CustomerReviewPage(items, total);
    }

    public Task<OrderReview?> GetOwnedByIdAsync(Guid customerId, Guid reviewId, CancellationToken cancellationToken) =>
        db.Reviews.Include(review => review.Media)
            .SingleOrDefaultAsync(review => review.Id == reviewId && review.CustomerId == customerId, cancellationToken);

    public Task<OrderReviewMedia?> GetMediaAsync(Guid reviewId, Guid mediaId, CancellationToken cancellationToken) =>
        db.ReviewMedia.AsNoTracking()
            .SingleOrDefaultAsync(media => media.ReviewId == reviewId && media.Id == mediaId, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);

    public async Task<IReadOnlyList<string>?> DeleteOwnedAsync(Guid customerId, Guid reviewId,
        CancellationToken cancellationToken)
    {
        var review = await GetOwnedByIdAsync(customerId, reviewId, cancellationToken);
        if (review is null) return null;
        var storageKeys = review.Media.Select(media => media.StorageKey).ToArray();
        db.Reviews.Remove(review);
        await db.SaveChangesAsync(cancellationToken);
        return storageKeys;
    }
}
