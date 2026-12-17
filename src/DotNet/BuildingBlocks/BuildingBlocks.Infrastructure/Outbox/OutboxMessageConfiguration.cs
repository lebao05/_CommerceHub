using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");

        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).ValueGeneratedNever();
        builder.Property(message => message.MessageType)
            .HasMaxLength(256)
            .IsRequired();
        builder.Property(message => message.Payload)
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(message => message.Headers)
            .HasColumnType("jsonb")
            .IsRequired();
        builder.Property(message => message.CreatedAt).IsRequired();
        builder.Property(message => message.Attempts).IsRequired();
        builder.Property(message => message.NextAttemptAt).IsRequired();

        builder.HasIndex(message => message.NextAttemptAt)
            .HasFilter("\"published_at\" IS NULL")
            .HasDatabaseName("ix_outbox_messages_unpublished");
    }
}
