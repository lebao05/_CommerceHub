using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notification.Domain.Entities;

namespace Notification.Infrastructure.Persistence.Configurations;

public class ProcessedMessageConfiguration : IEntityTypeConfiguration<ProcessedMessage>
{
    public void Configure(EntityTypeBuilder<ProcessedMessage> builder)
    {
        builder.ToTable("processed_messages");

        builder.HasKey(message => new { message.Consumer, message.EventId });
        builder.Property(message => message.EventId)
            .IsRequired();
        builder.Property(message => message.Consumer)
            .HasMaxLength(128)
            .IsRequired();
        builder.Property(message => message.ProcessedAt)
            .IsRequired();

        builder.HasIndex(message => message.EventId);
    }
}
