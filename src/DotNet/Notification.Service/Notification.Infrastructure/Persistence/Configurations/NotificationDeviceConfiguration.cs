using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entities;

namespace Notification.Infrastructure.Persistence.Configurations;

public class NotificationDeviceConfiguration : IEntityTypeConfiguration<NotificationDevice>
{
    public void Configure(EntityTypeBuilder<NotificationDevice> builder)
    {
        builder.ToTable("notification_devices");

        builder.HasKey(device => device.Id);
        builder.Property(device => device.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();
        builder.Property(device => device.UserId)
            .IsRequired();
        builder.Property(device => device.Token)
            .HasMaxLength(2048)
            .IsRequired();
        builder.Property(device => device.Provider)
            .HasMaxLength(64)
            .IsRequired();
        builder.Property(device => device.Platform)
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(device => device.IsActive)
            .HasDefaultValue(true)
            .IsRequired();
        builder.Property(device => device.LastSeenAt);
        builder.Property(device => device.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();
        builder.Property(device => device.Updated)
            .IsRequired(false);

        builder.HasIndex(device => device.Token)
            .IsUnique();
        builder.HasIndex(device => new { device.UserId, device.IsActive });
    }
}
