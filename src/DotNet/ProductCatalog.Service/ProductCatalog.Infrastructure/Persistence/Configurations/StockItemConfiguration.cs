using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;
using BuildingBlocks.Infrastructure.EfCore;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

public class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        builder.ToTable("stock_items", table =>
        {
            table.HasCheckConstraint("ck_stock_items_on_hand_nonnegative", "on_hand >= 0");
            table.HasCheckConstraint("ck_stock_items_reserved_nonnegative", "reserved >= 0");
            table.HasCheckConstraint("ck_stock_items_reserved_within_on_hand", "reserved <= on_hand");
            table.HasCheckConstraint("ck_stock_items_reorder_point_nonnegative", "reorder_point IS NULL OR reorder_point >= 0");
        });

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();

        builder.Property(item => item.VariantId)
            .IsRequired();

        builder.Property(item => item.OnHand)
            .HasPrecision(18, 4)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(item => item.Reserved)
            .HasPrecision(18, 4)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(item => item.ReorderPoint)
            .HasPrecision(18, 4);

        builder.Property(item => item.UpdatedBy)
            .HasMaxLength(64)
            .HasDefaultValue("system")
            .IsRequired();

        builder.Property(item => item.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();

        builder.Property(item => item.Updated)
            .HasColumnName("updated_at")
            .IsRequired(false);

        builder.HasOne<ProductVariant>()
            .WithOne()
            .HasForeignKey<StockItem>(item => item.VariantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(item => item.VariantId)
            .IsUnique();
    }
}
