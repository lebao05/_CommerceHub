using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entities;
using Notification.Domain.Enums;
using NotificationEntity = Notification.Domain.Entities.Notification;

namespace Notification.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<NotificationEntity>
{
    public void Configure(EntityTypeBuilder<NotificationEntity> builder)
    {
        builder.ToTable("notifications", table =>
        {
            table.HasCheckConstraint(
                "ck_notifications_status",
                "status IN ('queued', 'sending', 'sent', 'delivered', 'failed', 'skipped')");
            table.HasCheckConstraint("ck_notifications_retry_count", "retry_count >= 0");
        });

        builder.HasKey(notification => notification.Id);

        builder.Property(notification => notification.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();

        builder.Property(notification => notification.RecipientUserId);
        builder.Property(notification => notification.RecipientAddress)
            .HasMaxLength(512)
            .IsRequired();
        builder.Property(notification => notification.RecipientName)
            .HasMaxLength(256);
        builder.Property(notification => notification.Category)
            .HasMaxLength(80)
            .IsRequired();
        builder.Property(notification => notification.Channel)
            .HasConversion(
                channel => channel.ToString().ToLowerInvariant(),
                channel => Enum.Parse<NotificationChannel>(channel, ignoreCase: true))
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(notification => notification.Status)
            .HasConversion(
                status => status.ToString().ToLowerInvariant(),
                status => Enum.Parse<NotificationStatus>(status, ignoreCase: true))
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(notification => notification.TemplateId);
        builder.Property(notification => notification.IdempotencyKey)
            .HasMaxLength(256);
        builder.Property(notification => notification.Subject)
            .HasMaxLength(512);
        builder.Property(notification => notification.Title)
            .HasMaxLength(256);
        builder.Property(notification => notification.Body)
            .HasColumnType("text")
            .IsRequired();
        builder.Property(notification => notification.PayloadJson)
            .HasColumnType("jsonb");
        builder.Property(notification => notification.IsSecuritySensitive)
            .HasDefaultValue(false)
            .IsRequired();
        builder.Property(notification => notification.RetryCount)
            .HasDefaultValue(0)
            .IsRequired();
        builder.Property(notification => notification.ScheduledAt);
        builder.Property(notification => notification.NextAttemptAt);
        builder.Property(notification => notification.SentAt);
        builder.Property(notification => notification.DeliveredAt);
        builder.Property(notification => notification.ProviderMessageId)
            .HasMaxLength(256);
        builder.Property(notification => notification.FailureReason)
            .HasColumnType("text");
        builder.Property(notification => notification.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();
        builder.Property(notification => notification.Updated)
            .IsRequired(false);

        builder.HasOne<NotificationTemplate>()
            .WithMany()
            .HasForeignKey(notification => notification.TemplateId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(notification => notification.DeliveryAttempts)
            .WithOne()
            .HasForeignKey(attempt => attempt.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(notification => notification.DeliveryAttempts)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(notification => notification.IdempotencyKey)
            .IsUnique()
            .HasFilter("idempotency_key IS NOT NULL");
        builder.HasIndex(notification => new { notification.Status, notification.NextAttemptAt })
            .HasFilter("status = 'queued'");
        builder.HasIndex(notification => new { notification.RecipientUserId, notification.Created });
        builder.HasIndex(notification => notification.TemplateId);
    }
}
