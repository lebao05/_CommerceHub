using Cart.Domain.Entities;
using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;

namespace Cart.Infrastructure.Persistence;

public sealed class CartDbContext(DbContextOptions<CartDbContext> options) : AppDbContextBase(options)
{
    public DbSet<CartRow> Carts => Set<CartRow>();
    public DbSet<CartItemRow> Items => Set<CartItemRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartRow>(entity =>
        {
            entity.ToTable("carts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.CustomerId).HasColumnName("customer_id").IsRequired();
            entity.Property(x => x.Version).HasColumnName("version");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(x => x.CustomerId).IsUnique();
            entity.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.CartId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<CartItemRow>(entity =>
        {
            entity.ToTable("cart_items");
            entity.HasKey(x => new { x.CartId, x.VariantId });
            entity.Property(x => x.CartId).HasColumnName("cart_id");
            entity.Property(x => x.VariantId).HasColumnName("variant_id");
            entity.Property(x => x.Quantity).HasColumnName("quantity");
        });
    }
}

public sealed class CartRow
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public long Version { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<CartItemRow> Items { get; set; } = [];
}

public sealed class CartItemRow
{
    public Guid CartId { get; set; }
    public Guid VariantId { get; set; }
    public int Quantity { get; set; }
}
