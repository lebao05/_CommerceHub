using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Persistence.Configurations;

public sealed class OrderReviewConfiguration : IEntityTypeConfiguration<OrderReview>
{
    public void Configure(EntityTypeBuilder<OrderReview> builder)
    {
        builder.ToTable("order_reviews", table =>
        {
            table.HasCheckConstraint("ck_order_reviews_rating", "rating BETWEEN 1 AND 5");
            table.HasCheckConstraint("ck_order_reviews_content", "length(trim(content)) BETWEEN 1 AND 5000");
        });
        builder.HasKey(review => review.Id);
        builder.Property(review => review.Id).ValueGeneratedNever();
        builder.Property(review => review.CustomerId).IsRequired();
        builder.Property(review => review.OrderId).IsRequired();
        builder.Property(review => review.OrderItemId).IsRequired();
        builder.Property(review => review.ProductId).IsRequired();
        builder.Property(review => review.Rating).IsRequired();
        builder.Property(review => review.Content).HasMaxLength(5000).IsRequired();
        builder.Property(review => review.Created).HasColumnName("created_at").IsRequired();
        builder.Property(review => review.Updated).HasColumnName("updated_at");
        builder.HasIndex(review => review.OrderItemId).IsUnique().HasDatabaseName("ux_order_reviews_order_item");
        builder.HasIndex(review => new { review.ProductId, review.Created })
            .HasDatabaseName("ix_order_reviews_product_created");
        builder.HasIndex(review => new { review.CustomerId, review.Created })
            .HasDatabaseName("ix_order_reviews_customer_created");
        builder.HasOne<Order.Domain.Entities.Order>()
            .WithMany()
            .HasForeignKey(review => review.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<OrderItem>()
            .WithMany()
            .HasForeignKey(review => review.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(review => review.Media)
            .WithOne()
            .HasForeignKey(media => media.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(review => review.Media)
            .HasField("_media")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

public sealed class OrderReviewMediaConfiguration : IEntityTypeConfiguration<OrderReviewMedia>
{
    public void Configure(EntityTypeBuilder<OrderReviewMedia> builder)
    {
        builder.ToTable("order_review_media", table =>
        {
            table.HasCheckConstraint("ck_order_review_media_size_positive", "size_bytes > 0");
            table.HasCheckConstraint("ck_order_review_media_type", "media_type IN ('Image', 'Video')");
        });
        builder.HasKey(media => media.Id);
        builder.Property(media => media.Id).ValueGeneratedNever();
        builder.Property(media => media.ReviewId).IsRequired();
        builder.Property(media => media.MediaType).HasMaxLength(16).IsRequired();
        builder.Property(media => media.Url).HasMaxLength(512).IsRequired();
        builder.Property(media => media.StorageKey).HasMaxLength(512).IsRequired();
        builder.Property(media => media.FileName).HasMaxLength(255).IsRequired();
        builder.Property(media => media.ContentType).HasMaxLength(128).IsRequired();
        builder.Property(media => media.SizeBytes).IsRequired();
        builder.Property(media => media.DisplayOrder).IsRequired();
        builder.Property(media => media.Created).HasColumnName("created_at").IsRequired();
        builder.Property(media => media.Updated).HasColumnName("updated_at");
        builder.HasIndex(media => new { media.ReviewId, media.DisplayOrder })
            .HasDatabaseName("ix_order_review_media_review_order");
    }
}
