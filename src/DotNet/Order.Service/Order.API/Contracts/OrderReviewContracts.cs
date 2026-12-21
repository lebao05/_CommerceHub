using Microsoft.AspNetCore.Http;

namespace Order.API.Contracts;

public sealed class CreateOrderReviewForm
{
    public Guid OrderItemId { get; set; }
    public int Rating { get; set; }
    public string Content { get; set; } = string.Empty;
    public List<IFormFile> Files { get; set; } = [];
}

public sealed record UpdateOrderReviewRequest(int Rating, string Content);

public sealed record OrderReviewMediaResponse(
    Guid Id,
    string MediaType,
    string Url,
    string FileName,
    string ContentType,
    long SizeBytes,
    int DisplayOrder);

public sealed record OrderReviewResponse(
    Guid Id,
    Guid ProductId,
    Guid OrderItemId,
    int Rating,
    string Content,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<OrderReviewMediaResponse> Media);

public sealed record ProductReviewsResponse(
    Guid ProductId,
    int Page,
    int PageSize,
    int TotalCount,
    double? AverageRating,
    IReadOnlyList<OrderReviewResponse> Items);

public sealed record CustomerReviewsResponse(
    int Page,
    int PageSize,
    int TotalCount,
    IReadOnlyList<OrderReviewResponse> Items);
