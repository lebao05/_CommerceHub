using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entities;
using Notification.Domain.Enums;

namespace Notification.Infrastructure.Persistence.Configurations;

public class NotificationTemplateConfiguration : IEntityTypeConfiguration<NotificationTemplate>
{
    public void Configure(EntityTypeBuilder<NotificationTemplate> builder)
    {
        builder.ToTable("notification_templates", table =>
        {
            table.HasCheckConstraint("ck_notification_templates_version_positive", "version > 0");
        });

        builder.HasKey(template => template.Id);
        builder.Property(template => template.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();
        builder.Property(template => template.Key)
            .HasMaxLength(128)
            .IsRequired();
        builder.Property(template => template.Channel)
            .HasConversion(
                channel => channel.ToString().ToLowerInvariant(),
                channel => Enum.Parse<NotificationChannel>(channel, ignoreCase: true))
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(template => template.Locale)
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(template => template.Version)
            .IsRequired();
        builder.Property(template => template.Subject)
            .HasMaxLength(512);
        builder.Property(template => template.Title)
            .HasMaxLength(256);
        builder.Property(template => template.Body)
            .HasColumnType("text")
            .IsRequired();
        builder.Property(template => template.IsActive)
            .HasDefaultValue(true)
            .IsRequired();
        builder.Property(template => template.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();
        builder.Property(template => template.Updated)
            .IsRequired(false);

        builder.HasIndex(template => new
            {
                template.Key,
                template.Channel,
                template.Locale,
                template.Version
            })
            .IsUnique();
    }
}
