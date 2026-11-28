using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.Enums;
using BuildingBlocks.Infrastructure.EfCore;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations", table =>
        {
            table.HasCheckConstraint(
                "ck_reservations_status",
                "status IN ('pending', 'active', 'committed', 'released', 'expired')");
            table.HasCheckConstraint(
                "ck_reservations_committed_at",
                "(status = 'committed') = (committed_at IS NOT NULL)");
            table.HasCheckConstraint(
                "ck_reservations_released_at",
                "(status IN ('released', 'expired')) = (released_at IS NOT NULL)");
            table.HasCheckConstraint(
                "ck_reservations_release_reason",
                "(status IN ('released', 'expired')) = (release_reason IS NOT NULL)");
        });

        builder.HasKey(reservation => reservation.Id);

        builder.Property(reservation => reservation.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();

        builder.Property(reservation => reservation.OrderId)
            .IsRequired();

        builder.Property(reservation => reservation.Status)
            .HasConversion(
                status => status.ToString().ToLowerInvariant(),
                status => Enum.Parse<ReservationStatus>(status, ignoreCase: true))
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(reservation => reservation.ExpiresAt)
            .IsRequired();

        builder.Property(reservation => reservation.CommittedAt)
            .IsRequired(false);

        builder.Property(reservation => reservation.ReleasedAt)
            .IsRequired(false);

        builder.Property(reservation => reservation.ReleaseReason)
            .HasConversion(
                reason => reason.HasValue ? reason.Value.ToString().ToLowerInvariant() : null,
                reason => reason == null
                    ? null
                    : Enum.Parse<ReservationReleaseReason>(reason, ignoreCase: true))
            .HasMaxLength(64)
            .IsRequired(false);

        builder.Property(reservation => reservation.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();

        builder.Property(reservation => reservation.Updated)
            .IsRequired(false);

        builder.HasMany(reservation => reservation.Lines)
            .WithOne()
            .HasForeignKey(line => line.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(reservation => reservation.Lines)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(reservation => reservation.OrderId);
        builder.HasIndex(reservation => new { reservation.Status, reservation.ExpiresAt })
            .HasFilter("status = 'active'");
    }
}
