using BuildingBlocks.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Promotion.Domain.Entities;

namespace Promotion.Infrastructure.Persistence;

public sealed class PromotionDbContext(DbContextOptions<PromotionDbContext> options) : OutboxDbContextBase(options)
{
    public DbSet<PromotionRule> Promotions => Set<PromotionRule>();
    public DbSet<PromotionCategory> PromotionCategories => Set<PromotionCategory>();
    public DbSet<PromotionProduct> PromotionProducts => Set<PromotionProduct>();
    public DbSet<PromotionReservation> Reservations => Set<PromotionReservation>();
    public DbSet<PromotionOrderWorkflow> OrderWorkflows => Set<PromotionOrderWorkflow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PromotionRule>(entity =>
        {
            entity.ToTable("promotions"); entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
            entity.Property(x => x.Type).HasColumnName("type").HasMaxLength(16).IsRequired();
            entity.Property(x => x.DiscountType).HasColumnName("discount_type").HasMaxLength(16).IsRequired();
            entity.Property(x => x.DiscountValue).HasColumnName("discount_value").HasPrecision(18, 4);
            entity.Property(x => x.MinimumOrderAmount).HasColumnName("minimum_order_amount").HasPrecision(18, 4);
            entity.Property(x => x.MaximumDiscountAmount).HasColumnName("maximum_discount_amount").HasPrecision(18, 4);
            entity.Property(x => x.TotalUsageLimit).HasColumnName("total_usage_limit");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(64);
            entity.Property(x => x.StartAt).HasColumnName("start_at"); entity.Property(x => x.EndAt).HasColumnName("end_at");
            entity.Property(x => x.Active).HasColumnName("active"); entity.Property(x => x.Created).HasColumnName("created_at");
            entity.Property(x => x.Updated).HasColumnName("updated_at");
            entity.Ignore(x => x.DomainEvents); entity.Ignore(x => x.CategoryIds); entity.Ignore(x => x.ProductIds);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasMany(x => x.Categories).WithOne().HasForeignKey(x => x.PromotionId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(x => x.Products).WithOne().HasForeignKey(x => x.PromotionId).OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(x => x.Categories).UsePropertyAccessMode(PropertyAccessMode.Field);
            entity.Navigation(x => x.Products).UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        modelBuilder.Entity<PromotionCategory>(e => { e.ToTable("promotion_categories"); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); e.Property(x => x.PromotionId).HasColumnName("promotion_id"); e.Property(x => x.CategoryId).HasColumnName("category_id"); e.Ignore(x => x.Created); e.Ignore(x => x.Updated); e.HasIndex(x => new { x.PromotionId, x.CategoryId }).IsUnique(); });
        modelBuilder.Entity<PromotionProduct>(e => { e.ToTable("promotion_products"); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); e.Property(x => x.PromotionId).HasColumnName("promotion_id"); e.Property(x => x.ProductId).HasColumnName("product_id"); e.Ignore(x => x.Created); e.Ignore(x => x.Updated); e.HasIndex(x => new { x.PromotionId, x.ProductId }).IsUnique(); });
        modelBuilder.Entity<PromotionReservation>(e => { e.ToTable("promotion_reservations"); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("id"); e.Property(x => x.PromotionId).HasColumnName("promotion_id"); e.Property(x => x.OrderId).HasColumnName("order_id"); e.Property(x => x.CustomerId).HasColumnName("customer_id"); e.Property(x => x.RequestHash).HasColumnName("request_hash"); e.Property(x => x.DiscountAmount).HasColumnName("discount_amount").HasPrecision(18,4); e.Property(x => x.Status).HasColumnName("status"); e.Property(x => x.ExpiresAt).HasColumnName("expires_at"); e.Property(x => x.Created).HasColumnName("created_at"); e.Ignore(x => x.Updated); e.HasIndex(x => x.OrderId).IsUnique(); });
        modelBuilder.Entity<PromotionOrderWorkflow>(e => { e.ToTable("promotion_order_workflows"); e.HasKey(x => x.Id); e.Property(x => x.Id).HasColumnName("order_id"); e.Property(x => x.Decision).HasColumnName("decision").HasColumnType("jsonb"); e.Property(x => x.Settlement).HasColumnName("settlement"); e.Ignore(x => x.Updated); e.Ignore(x => x.DomainEvents); });
    }
}



