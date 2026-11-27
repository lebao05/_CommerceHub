using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

public class ProductCategoryConfiguration : IEntityTypeConfiguration<ProductCategory>
{
    public void Configure(EntityTypeBuilder<ProductCategory> builder)
    {
        builder.ToTable("product_categories");

        builder.HasKey(link => new { link.ProductId, link.CategoryId });

        builder.Property(link => link.ProductId)
            .IsRequired();

        builder.Property(link => link.CategoryId)
            .IsRequired();

        builder.Property(link => link.Position)
            .IsRequired();

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(link => link.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(link => link.CategoryId);
        builder.HasIndex(link => new { link.ProductId, link.Position })
            .IsUnique();
    }
}
