using BuildingBlocks.Infrastructure.EfCore;
using Cart.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using CartEntity = Cart.Domain.Entities.Cart;

namespace Cart.Infrastructure.Persistence;

public sealed class CartDbContext(DbContextOptions<CartDbContext> options) : AppDbContextBase(options)
{
    public DbSet<CartEntity> Carts => Set<CartEntity>();
    public DbSet<CartItem> Items => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CartEntity>(entity =>
        {
            entity.ToTable("carts");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.CustomerId).HasColumnName("customer_id").IsRequired();
            entity.Property(x => x.Version).HasColumnName("version").IsConcurrencyToken();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at");
            entity.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            entity.HasIndex(x => x.CustomerId).IsUnique();
            entity.HasMany(x => x.Items).WithOne().HasForeignKey("cart_id").OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(x => x.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("cart_items");
            entity.HasKey("cart_id", nameof(CartItem.VariantId));
            entity.Property<Guid>("cart_id").HasColumnName("cart_id");
            entity.Property(x => x.VariantId).HasColumnName("variant_id");
            entity.Property(x => x.ProductId).HasColumnName("product_id");
            entity.Property(x => x.Quantity).HasColumnName("quantity");
        });
    }
}
