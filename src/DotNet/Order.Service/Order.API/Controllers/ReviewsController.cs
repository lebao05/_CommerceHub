using System.Security.Claims;
using BuildingBlocks.Core.Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Order.Application.Reviews;
using Order.API.Contracts;
using Order.Application.Abstractions;
using Order.Domain.Entities;

namespace Order.API.Controllers;

[ApiController]
[Route("api/reviews")]
[Authorize]
[Produces("application/json")]
public sealed class ReviewsController : ApiController
{
    private readonly IOrderFileStorage _files;
    private readonly ILogger<ReviewsController> _logger;

    public ReviewsController(ISender sender, IOrderFileStorage files, ILogger<ReviewsController> logger)
        : base(sender)
    {
        _files = files;
        _logger = logger;
    }
    private static readonly HashSet<string> ImageTypes = new(StringComparer.OrdinalIgnoreCase)
        { "image/jpeg", "image/png", "image/webp", "image/gif" };
    private static readonly HashSet<string> VideoTypes = new(StringComparer.OrdinalIgnoreCase)
        { "video/mp4", "video/webm", "video/quicktime" };

    [HttpGet("products/{productId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProductReviewsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProductReviewsResponse>> GetProductReviews(
        Guid productId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty) return BadRequest(new { error = "Product ID is required." });
        if (page < 1 || pageSize is < 1 or > 50)
            return BadRequest(new { error = "Page must be positive and pageSize must be between 1 and 50." });

        var result = await _sender.Send(new GetProductReviewsQuery(productId, page, pageSize), cancellationToken);
        return Ok(new ProductReviewsResponse(productId, page, pageSize, result.TotalCount,
            result.AverageRating, result.Items.Select(ToResponse).ToArray()));
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(CustomerReviewsResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CustomerReviewsResponse>> GetMyReviews(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCustomerId(out var customerId)) return Unauthorized();
        if (page < 1 || pageSize is < 1 or > 50)
            return BadRequest(new { error = "Page must be positive and pageSize must be between 1 and 50." });
        var result = await _sender.Send(new GetCustomerReviewsQuery(customerId, page, pageSize), cancellationToken);
        return Ok(new CustomerReviewsResponse(page, pageSize, result.TotalCount,
            result.Items.Select(ToResponse).ToArray()));
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(160 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 160 * 1024 * 1024)]
    [ProducesResponseType(typeof(OrderReviewResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrderReviewResponse>> Create(
        [FromForm] CreateOrderReviewForm request, CancellationToken cancellationToken)
    {
        if (!TryGetCustomerId(out var customerId)) return Unauthorized();
        var error = Validate(request.Rating, request.Content);
        if (error is not null) return BadRequest(new { error });
        if (request.OrderItemId == Guid.Empty) return BadRequest(new { error = "A purchased order item is required." });

        var item = await _sender.Send(new FindReviewableOrderItemQuery(customerId, request.OrderItemId), cancellationToken);
        if (item is null)
            return StatusCode(StatusCodes.Status403Forbidden,
                new { error = "Reviews can only be submitted by the buyer after the order is completed." });
        if (await _sender.Send(new HasReviewForItemQuery(item.OrderItemId), cancellationToken))
            return Conflict(new { error = "This purchased item has already been reviewed." });

        var mediaError = ValidateFiles(request.Files);
        if (mediaError is not null) return BadRequest(new { error = mediaError });

        var review = OrderReview.Create(customerId, item.OrderId, item.OrderItemId, item.ProductId,
            request.Rating, request.Content);
        var uploadedKeys = new List<string>();
        try
        {
            var displayOrder = 0;
            foreach (var file in request.Files.Where(file => file.Length > 0))
            {
                var fileName = Path.GetFileName(file.FileName);
                await using var stream = file.OpenReadStream();
                var storageKey = await _files.UploadAsync(stream, fileName, file.ContentType, cancellationToken);
                uploadedKeys.Add(storageKey);
                var mediaType = file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ? "Image" : "Video";
                review.AddMedia(OrderReviewMedia.Create(review.Id, mediaType, storageKey, fileName,
                    file.ContentType, file.Length, displayOrder++));
            }

            await _sender.Send(new CreateOrderReviewCommand(review), cancellationToken);
            return Created($"/api/reviews/products/{review.ProductId}", ToResponse(review));
        }
        catch (DbUpdateException exception) when (HasUniqueViolation(exception))
        {
            await DeleteUploadedFilesAsync(uploadedKeys);
            return Conflict(new { error = "This purchased item has already been reviewed." });
        }
        catch
        {
            await DeleteUploadedFilesAsync(uploadedKeys);
            throw;
        }
    }

    [HttpPut("{reviewId:guid}")]
    [ProducesResponseType(typeof(OrderReviewResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderReviewResponse>> Update(
        Guid reviewId, UpdateOrderReviewRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCustomerId(out var customerId)) return Unauthorized();
        var error = Validate(request.Rating, request.Content);
        if (error is not null) return BadRequest(new { error });
        var review = await _sender.Send(new UpdateOrderReviewCommand(customerId, reviewId,
            request.Rating, request.Content), cancellationToken);
        if (review is null) return NotFound();
        return Ok(ToResponse(review));
    }

    [HttpDelete("{reviewId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid reviewId, CancellationToken cancellationToken)
    {
        if (!TryGetCustomerId(out var customerId)) return Unauthorized();
        var storageKeys = await _sender.Send(new DeleteOrderReviewCommand(customerId, reviewId), cancellationToken);
        if (storageKeys is null) return NotFound();
        await DeleteUploadedFilesAsync(storageKeys);
        return NoContent();
    }

    [HttpGet("{reviewId:guid}/media/{mediaId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMedia(Guid reviewId, Guid mediaId, CancellationToken cancellationToken)
    {
        var media = await _sender.Send(new GetOrderReviewMediaQuery(reviewId, mediaId), cancellationToken);
        if (media is null) return NotFound();
        var stream = await _files.OpenReadAsync(media.StorageKey, cancellationToken);
        return stream is null ? NotFound() : File(stream, media.ContentType, enableRangeProcessing: true);
    }

    private bool TryGetCustomerId(out Guid customerId)
    {
        var subject = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(subject, out customerId);
    }

    private static string? Validate(int rating, string? content)
    {
        if (rating is < 1 or > 5) return "Rating must be from 1 to 5.";
        if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > 5000)
            return "Review content is required and must be at most 5000 characters.";
        return null;
    }

    private static string? ValidateFiles(IReadOnlyCollection<IFormFile> files)
    {
        var nonEmptyFiles = files.Where(file => file.Length > 0).ToArray();
        if (nonEmptyFiles.Length != files.Count) return "Empty media files are not allowed.";
        if (nonEmptyFiles.Count(file => ImageTypes.Contains(file.ContentType)) > 5)
            return "A review can include up to 5 images.";
        if (nonEmptyFiles.Count(file => VideoTypes.Contains(file.ContentType)) > 1)
            return "A review can include up to 1 video.";
        if (nonEmptyFiles.Any(file => !ImageTypes.Contains(file.ContentType) && !VideoTypes.Contains(file.ContentType)))
            return "Supported media types are JPEG, PNG, WebP, GIF, MP4, WebM, and QuickTime video.";
        if (nonEmptyFiles.Any(file => ImageTypes.Contains(file.ContentType) && file.Length > 10 * 1024 * 1024))
            return "Each image must be 10 MB or smaller.";
        if (nonEmptyFiles.Any(file => VideoTypes.Contains(file.ContentType) && file.Length > 100 * 1024 * 1024))
            return "The video must be 100 MB or smaller.";
        if (nonEmptyFiles.Any(file => string.IsNullOrWhiteSpace(Path.GetFileName(file.FileName)) || Path.GetFileName(file.FileName).Length > 255))
            return "Media file names must contain between 1 and 255 characters.";
        return null;
    }

    private static OrderReviewResponse ToResponse(OrderReview review) => new(
        review.Id,
        review.ProductId,
        review.OrderItemId,
        review.Rating,
        review.Content,
        review.Created,
        review.Updated,
        review.Media.OrderBy(media => media.DisplayOrder).Select(media => new OrderReviewMediaResponse(
            media.Id,
            media.MediaType,
            media.Url,
            media.FileName,
            media.ContentType,
            media.SizeBytes,
            media.DisplayOrder)).ToArray());

    private async Task DeleteUploadedFilesAsync(IEnumerable<string> storageKeys)
    {
        foreach (var storageKey in storageKeys)
        {
            try { await _files.DeleteAsync(storageKey, CancellationToken.None); }
            catch (Exception exception) { _logger.LogWarning(exception, "Failed to clean up review media object {StorageKey}", storageKey); }
        }
    }

    private static bool HasUniqueViolation(DbUpdateException exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
            if (current is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }) return true;
        return false;
    }
}
