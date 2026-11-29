using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entities;
using Notification.Domain.Enums;

namespace Notification.Infrastructure.Persistence.Configurations;

public class NotificationDeliveryAttemptConfiguration : IEntityTypeConfiguration<NotificationDeliveryAttempt>
{
    public void Configure(EntityTypeBuilder<NotificationDeliveryAttempt> builder)
    {
        builder.ToTable("notification_delivery_attempts", table =>
        {
            table.HasCheckConstraint(
                "ck_notification_delivery_attempts_attempt_number_positive",
                "attempt_number > 0");
            table.HasCheckConstraint(
                "ck_notification_delivery_attempts_status",
                "status IN ('inprogress', 'succeeded', 'failed')");
        });

        builder.HasKey(attempt => attempt.Id);
        builder.Property(attempt => attempt.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();
        builder.Property(attempt => attempt.NotificationId)
            .IsRequired();
        builder.Property(attempt => attempt.AttemptNumber)
            .IsRequired();
        builder.Property(attempt => attempt.Provider)
            .HasMaxLength(64)
            .IsRequired();
        builder.Property(attempt => attempt.Status)
            .HasConversion(
                status => status.ToString().ToLowerInvariant(),
                status => Enum.Parse<DeliveryAttemptStatus>(status, ignoreCase: true))
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(attempt => attempt.ProviderMessageId)
            .HasMaxLength(256);
        builder.Property(attempt => attempt.ErrorCode)
            .HasMaxLength(128);
        builder.Property(attempt => attempt.ErrorMessage)
            .HasColumnType("text");
        builder.Property(attempt => attempt.StartedAt)
            .IsRequired();
        builder.Property(attempt => attempt.CompletedAt);
        builder.Property(attempt => attempt.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();
        builder.Property(attempt => attempt.Updated)
            .IsRequired(false);

        builder.HasIndex(attempt => new { attempt.NotificationId, attempt.AttemptNumber })
            .IsUnique();
        builder.HasIndex(attempt => attempt.ProviderMessageId);
    }
}
