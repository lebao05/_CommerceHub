using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Persistence.Configurations;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items", table =>
            table.HasCheckConstraint("ck_order_items_quantity_positive", "quantity > 0"));

        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedNever();
        builder.Property(item => item.OrderId).IsRequired();
        builder.Property(item => item.ProductId).IsRequired();
        builder.Property(item => item.VariantId).IsRequired();
        builder.Property(item => item.ProductName).HasMaxLength(256).IsRequired();
        builder.Property(item => item.Quantity).HasPrecision(18, 4).IsRequired();
        builder.Property(item => item.UnitPrice).HasPrecision(18, 4).IsRequired();
        builder.Property(item => item.Created).HasColumnName("created_at").IsRequired();
        builder.Property(item => item.Updated).HasColumnName("updated_at");

        builder.HasIndex(item => item.OrderId)
            .HasDatabaseName("ix_order_items_order");
        builder.HasIndex(item => item.VariantId)
            .HasDatabaseName("ix_order_items_variant");
        builder.HasIndex(item => item.ProductId)
            .HasDatabaseName("ix_order_items_product");
    }
}
