using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;
using BuildingBlocks.Infrastructure.EfCore;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

public class ReservationLineConfiguration : IEntityTypeConfiguration<ReservationLine>
{
    public void Configure(EntityTypeBuilder<ReservationLine> builder)
    {
        builder.ToTable("reservation_lines", table =>
        {
            table.HasCheckConstraint("ck_reservation_lines_quantity_positive", "quantity > 0");
        });

        builder.HasKey(line => line.Id);

        builder.Property(line => line.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();

        builder.Property(line => line.ReservationId)
            .IsRequired();

        builder.Property(line => line.VariantId)
            .IsRequired();

        builder.Property(line => line.Quantity)
            .HasPrecision(18, 4)
            .IsRequired();

        builder.Property(line => line.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();

        builder.Property(line => line.Updated)
            .IsRequired(false);

        builder.HasOne<ProductVariant>()
            .WithMany()
            .HasForeignKey(line => line.VariantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(line => new { line.ReservationId, line.VariantId })
            .IsUnique();

        builder.HasIndex(line => line.VariantId);
    }
}
