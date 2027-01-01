using Customer.Domain;
using Microsoft.EntityFrameworkCore;

namespace Customer.Infrastructure.Persistence;

public sealed class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public DbSet<CustomerProfile> Customers => Set<CustomerProfile>();
    public DbSet<CustomerAddress> Addresses => Set<CustomerAddress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var customer = modelBuilder.Entity<CustomerProfile>();
        customer.ToTable("customers", table => table.HasCheckConstraint(
            "ck_customers_gender", "gender IS NULL OR gender IN ('male','female','other')"));
        customer.HasKey(item => item.IdentityUserId);
        customer.Property(item => item.IdentityUserId).HasColumnName("identity_user_id").HasColumnType("text");
        customer.Property(item => item.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
        customer.Property(item => item.Phone).HasColumnName("phone").HasMaxLength(32);
        customer.Property(item => item.Gender).HasColumnName("gender").HasMaxLength(16);
        customer.Property(item => item.DateOfBirth).HasColumnName("date_of_birth").HasColumnType("date");
        customer.Property(item => item.NotificationsEnabled).HasColumnName("notifications_enabled").HasDefaultValue(true);
        customer.Property(item => item.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone");
        customer.Property(item => item.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone");

        var address = modelBuilder.Entity<CustomerAddress>();
        address.ToTable("customer_addresses");
        address.HasKey(item => item.Id);
        address.Property(item => item.Id).HasColumnName("id");
        address.Property(item => item.IdentityUserId).HasColumnName("identity_user_id").HasColumnType("text").IsRequired();
        address.Property(item => item.Label).HasColumnName("label").HasMaxLength(40).IsRequired();
        address.Property(item => item.RecipientName).HasColumnName("recipient_name").HasMaxLength(120).IsRequired();
        address.Property(item => item.Phone).HasColumnName("phone").HasMaxLength(32).IsRequired();
        address.Property(item => item.Street).HasColumnName("street").HasMaxLength(240).IsRequired();
        address.Property(item => item.City).HasColumnName("city").HasMaxLength(120).IsRequired();
        address.Property(item => item.Province).HasColumnName("province").HasMaxLength(120);
        address.Property(item => item.IsDefault).HasColumnName("is_default").HasDefaultValue(false);
        address.Property(item => item.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone");
        address.Property(item => item.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone");
        address.HasOne<CustomerProfile>().WithMany().HasForeignKey(item => item.IdentityUserId).OnDelete(DeleteBehavior.Cascade);
        address.HasIndex(item => item.IdentityUserId).HasDatabaseName("ix_customer_addresses_identity_user_id");
        address.HasIndex(item => item.IdentityUserId).IsUnique().HasFilter("is_default").HasDatabaseName("ux_customer_addresses_one_default");
    }
}
