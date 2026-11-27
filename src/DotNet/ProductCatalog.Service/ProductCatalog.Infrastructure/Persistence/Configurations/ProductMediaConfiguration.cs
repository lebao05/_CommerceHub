using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

public sealed class ProductMediaConfiguration : IEntityTypeConfiguration<ProductMedia>
{
    public void Configure(EntityTypeBuilder<ProductMedia> builder)
    {
        builder.ToTable("product_media");

        builder.HasKey(media => media.Id);

        builder.Property(media => media.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();

        builder.Property(media => media.ProductId)
            .IsRequired();

        builder.Property(media => media.StorageKey)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(media => media.FileName)
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(media => media.ContentType)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(media => media.SizeBytes)
            .IsRequired();

        builder.Property(media => media.MediaType)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(media => media.DisplayOrder)
            .IsRequired();

        builder.Property(media => media.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();

        builder.Property(media => media.Updated)
            .IsRequired(false);

        builder.HasOne<Product>()
            .WithMany(product => product.Media)
            .HasForeignKey(media => media.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(media => new { media.ProductId, media.DisplayOrder })
            .IsUnique();
    }
}
