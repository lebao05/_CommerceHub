using Merchandise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Merchandise.Infrastructure.Persistence.Configurations;

public sealed class StockDecisionConfiguration : IEntityTypeConfiguration<StockDecision>
{
    public void Configure(EntityTypeBuilder<StockDecision> builder)
    {
        builder.ToTable("stock_decisions");
        builder.HasKey(x => x.OrderId);
        builder.Property(x => x.OrderId).ValueGeneratedNever();
        builder.Property(x => x.Reason).HasMaxLength(128);
    }
}