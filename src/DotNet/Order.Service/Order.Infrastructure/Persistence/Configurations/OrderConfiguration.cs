using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;
using OrderEntity = Order.Domain.Entities.Order;

namespace Order.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.ToTable("orders", table =>
        {
            table.HasCheckConstraint("ck_orders_subtotal_nonnegative", "subtotal >= 0");
            table.HasCheckConstraint("ck_orders_shipping_fee_nonnegative", "shipping_fee >= 0");
            table.HasCheckConstraint("ck_orders_discount_nonnegative", "discount_amount >= 0 AND discount_amount <= subtotal");
            table.HasCheckConstraint("ck_orders_grand_total", "grand_total = subtotal + shipping_fee - discount_amount");
        });

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();
        builder.Property(order => order.CustomerId).IsRequired();
        builder.Property(order => order.CustomerPhone).HasMaxLength(32);
        builder.Property(order => order.OrderStatus)
            .HasConversion<string>()
            .HasMaxLength(24)
            .IsRequired();
        builder.Property(order => order.Subtotal).HasPrecision(18, 4);
        builder.Property(order => order.ShippingFee).HasPrecision(18, 4);
        builder.Property(order => order.DiscountAmount).HasPrecision(18, 4).HasDefaultValue(0m);
        builder.Property(order => order.GrandTotal).HasPrecision(18, 4);
        builder.Property(order => order.IdempotencyKey).HasMaxLength(128);
        builder.Property(order => order.PlacedAt).IsRequired();
        builder.Property(order => order.CancelReason).HasMaxLength(128);
        builder.Property(order => order.ShippingAddress)
            .HasConversion(
                address => JsonConvert.SerializeObject(address),
                json => JsonConvert.DeserializeObject<Address>(json)!)
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(order => order.Notes).HasMaxLength(1024);
        builder.Property(order => order.Channel)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(order => order.Created).HasColumnName("created_at").IsRequired();
        builder.Property(order => order.Updated).HasColumnName("updated_at");
        builder.Ignore(order => order.Xmin);
        builder.Property<uint>("xmin").IsRowVersion();

        builder.HasIndex(order => order.IdempotencyKey)
            .IsUnique()
            .HasFilter("\"idempotency_key\" IS NOT NULL");
        builder.HasIndex(order => new { order.CustomerId, order.PlacedAt })
            .HasDatabaseName("ix_orders_customer_placed");
        builder.HasIndex(order => new { order.OrderStatus, order.PlacedAt })
            .HasDatabaseName("ix_orders_status_placed");

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(order => order.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(order => order.Shipments)
            .WithOne()
            .HasForeignKey(shipment => shipment.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(order => order.Shipments)
            .HasField("_shipments")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(order => order.Payment)
            .WithOne()
            .HasForeignKey<Payment>(payment => payment.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
