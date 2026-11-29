using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entities;
using Notification.Domain.Enums;

namespace Notification.Infrastructure.Persistence.Configurations;

public class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("notification_preferences");

        builder.HasKey(preference => preference.Id);
        builder.Property(preference => preference.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();
        builder.Property(preference => preference.UserId)
            .IsRequired();
        builder.Property(preference => preference.Channel)
            .HasConversion(
                channel => channel.ToString().ToLowerInvariant(),
                channel => Enum.Parse<NotificationChannel>(channel, ignoreCase: true))
            .HasMaxLength(16)
            .IsRequired();
        builder.Property(preference => preference.Category)
            .HasMaxLength(80)
            .IsRequired();
        builder.Property(preference => preference.IsEnabled)
            .IsRequired();
        builder.Property(preference => preference.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();
        builder.Property(preference => preference.Updated)
            .IsRequired(false);

        builder.HasIndex(preference => new
            {
                preference.UserId,
                preference.Channel,
                preference.Category
            })
            .IsUnique();
    }
}
