using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Persistence.Configurations;

public sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("shipments");

        builder.HasKey(shipment => shipment.Id);
        builder.Property(shipment => shipment.Id).ValueGeneratedNever();
        builder.Property(shipment => shipment.OrderId).IsRequired();
        builder.Property(shipment => shipment.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(shipment => shipment.Carrier).HasMaxLength(32);
        builder.Property(shipment => shipment.ShippingFee).HasPrecision(18, 4).IsRequired();
        builder.Property(shipment => shipment.Created).HasColumnName("created_at").IsRequired();
        builder.Property(shipment => shipment.Updated).HasColumnName("updated_at");

        builder.HasIndex(shipment => shipment.OrderId)
            .HasDatabaseName("ix_shipments_order");
        builder.HasIndex(shipment => shipment.Status)
            .HasDatabaseName("ix_shipments_status");
    }
}
