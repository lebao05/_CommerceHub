using Content.Domain;
using Microsoft.EntityFrameworkCore;

namespace Content.Infrastructure.Persistence;

public sealed class ContentDbContext(DbContextOptions<ContentDbContext> options) : DbContext(options)
{
    public DbSet<Campaign> Campaigns => Set<Campaign>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var campaign = modelBuilder.Entity<Campaign>();
        campaign.ToTable("campaigns");
        campaign.HasKey(item => item.Id);
        campaign.Property(item => item.Id).HasColumnName("id");
        campaign.Ignore(item => item.Created);
        campaign.Ignore(item => item.Updated);
        campaign.Property(item => item.Kind).HasColumnName("kind").HasMaxLength(16).IsRequired();
        campaign.Property(item => item.Title).HasColumnName("title").HasMaxLength(160).IsRequired();
        campaign.Property(item => item.Description).HasColumnName("description").HasMaxLength(2000).IsRequired();
        campaign.Property(item => item.ImageUrl).HasColumnName("image_url").HasMaxLength(2048);
        campaign.Property(item => item.LinkUrl).HasColumnName("link_url").HasMaxLength(2048);
        campaign.Property(item => item.LinkLabel).HasColumnName("link_label").HasMaxLength(120);
        campaign.Property(item => item.StartsAt).HasColumnName("starts_at").IsRequired();
        campaign.Property(item => item.EndsAt).HasColumnName("ends_at").IsRequired();
        campaign.Property(item => item.Enabled).HasColumnName("enabled").IsRequired();
        campaign.Property(item => item.SortOrder).HasColumnName("sort_order").IsRequired();
    }
}
