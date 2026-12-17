using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(payment => payment.Id);
        builder.Property(payment => payment.Id).ValueGeneratedNever();
        builder.Property(payment => payment.OrderId).IsRequired();
        builder.Property(payment => payment.Provider)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(payment => payment.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(payment => payment.Amount).HasPrecision(18, 4).IsRequired();
        builder.Property(payment => payment.Currency)
            .HasColumnType("char(3)")
            .HasMaxLength(3)
            .IsRequired();
        builder.Property(payment => payment.ProviderChargeId).HasMaxLength(128);
        builder.Property(payment => payment.IdempotencyKey).HasMaxLength(128);
        builder.Property(payment => payment.FailureReason).HasMaxLength(256);
        builder.Property(payment => payment.Created).HasColumnName("created_at").IsRequired();
        builder.Property(payment => payment.Updated).HasColumnName("updated_at");

        builder.HasIndex(payment => payment.OrderId)
            .IsUnique()
            .HasDatabaseName("ix_payments_order");
    }
}
