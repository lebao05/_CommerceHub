using BuildingBlocks.Core.Domain;

namespace Order.Domain.Entities;

public sealed class OrderReview : EntityBase
{
    private readonly List<OrderReviewMedia> _media = [];

    public Guid CustomerId { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid OrderItemId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Rating { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public IReadOnlyCollection<OrderReviewMedia> Media => _media.AsReadOnly();

    private OrderReview() { }

    public static OrderReview Create(Guid customerId, Guid orderId, Guid orderItemId, Guid productId,
        int rating, string content)
    {
        Validate(rating, content);
        return new OrderReview
        {
            CustomerId = customerId,
            OrderId = orderId,
            OrderItemId = orderItemId,
            ProductId = productId,
            Rating = rating,
            Content = content.Trim()
        };
    }

    public void Update(int rating, string content)
    {
        Validate(rating, content);
        Rating = rating;
        Content = content.Trim();
        Updated = DateTime.UtcNow;
    }

    public void AddMedia(OrderReviewMedia media) => _media.Add(media);

    private static void Validate(int rating, string content)
    {
        if (rating is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be from 1 to 5.");
        if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > 5000)
            throw new ArgumentException("Review content is required and must be at most 5000 characters.", nameof(content));
    }
}

public sealed class OrderReviewMedia : EntityBase
{
    public Guid ReviewId { get; private set; }
    public string MediaType { get; private set; } = string.Empty;
    public string Url { get; private set; } = string.Empty;
    public string StorageKey { get; private set; } = string.Empty;
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public int DisplayOrder { get; private set; }

    private OrderReviewMedia() { }

    public static OrderReviewMedia Create(Guid reviewId, string mediaType, string storageKey,
        string fileName, string contentType, long sizeBytes, int displayOrder)
    {
        if (mediaType is not ("Image" or "Video")) throw new ArgumentOutOfRangeException(nameof(mediaType));
        if (string.IsNullOrWhiteSpace(storageKey)) throw new ArgumentException("Storage key is required.", nameof(storageKey));
        if (sizeBytes <= 0) throw new ArgumentOutOfRangeException(nameof(sizeBytes));
        var media = new OrderReviewMedia
        {
            ReviewId = reviewId,
            MediaType = mediaType,
            StorageKey = storageKey,
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            DisplayOrder = displayOrder
        };
        media.Url = $"/api/reviews/{reviewId}/media/{media.Id}";
        return media;
    }
}
