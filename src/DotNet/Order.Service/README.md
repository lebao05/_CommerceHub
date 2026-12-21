# Order.Service reviews

Order.Service owns the review API and schema. A customer can review one order item after its order reaches `Completed`. The service derives the customer ID from the validated Identity subject and verifies the item belongs to that customer. A unique database index enforces one review per purchased order item.

Review fields are rating and content. Reviews have no title, moderation status, or variant ID. Review media metadata is stored in `order_review_media`. Its `url` is a stable Order API media route and its `storage_key` points to the AWS S3 object.

## API

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/api/reviews/products/{productId}?page=1&pageSize=10` | Public paginated reviews and average rating |
| GET | `/api/reviews/me?page=1&pageSize=10` | Current customer's reviews |
| POST | `/api/reviews` | Create a review with multipart fields `orderItemId`, `rating`, `content`, and optional repeated `files` |
| PUT | `/api/reviews/{reviewId}` | Update rating and content for the caller's review |
| DELETE | `/api/reviews/{reviewId}` | Delete the caller's review and its S3 media |
| GET | `/api/reviews/{reviewId}/media/{mediaId}` | Read an image or video from S3 through Order.Service |

Uploads accept up to five images and one video. Images are limited to 10 MB each and video to 100 MB. Supported types are JPEG, PNG, WebP, GIF, MP4, WebM, and QuickTime video.

AWS configuration uses the shared `AwsS3FileStorage` options in `Order.API/appsettings.json` and the AWS SDK credential chain. `IOrderFileStorage` is the application-facing abstraction. `OrderFileStorage` delegates to the shared BuildingBlocks `IFileStorage`, registered with its AWS S3 implementation.

The `AddOrderReviews` EF migration creates both review tables and their indexes. Apply it with the normal Order database migration command.
