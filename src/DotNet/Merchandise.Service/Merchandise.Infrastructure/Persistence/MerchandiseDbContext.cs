using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Infrastructure.EfCore;
using BuildingBlocks.Infrastructure.Outbox;
using Merchandise.Domain.Entities;

namespace Merchandise.Infrastructure.Persistence;

public class MerchandiseDbContext : OutboxDbContextBase
{
    public MerchandiseDbContext(DbContextOptions<MerchandiseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ProductOption> ProductOptions => Set<ProductOption>();
    public DbSet<ProductOptionValue> ProductOptionValues => Set<ProductOptionValue>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductVariantOption> ProductVariantOptions => Set<ProductVariantOption>();
    public DbSet<ProductMedia> ProductMedia => Set<ProductMedia>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationLine> ReservationLines => Set<ReservationLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension(Consts.UuidGenerator);

        modelBuilder.Entity<Product>().Ignore(product => product.DomainEvents);
        modelBuilder.Entity<Brand>().Ignore(brand => brand.DomainEvents);
        modelBuilder.Entity<Category>().Ignore(category => category.DomainEvents);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MerchandiseDbContext).Assembly);
    }
}
