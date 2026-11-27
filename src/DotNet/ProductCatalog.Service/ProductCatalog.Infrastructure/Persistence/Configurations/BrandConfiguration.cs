using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Persistence.Configurations;

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("brands");

        builder.HasKey(brand => brand.Id);

        builder.Property(brand => brand.Id)
            .HasDefaultValueSql(Consts.UuidAlgorithm)
            .IsRequired();

        builder.Property(brand => brand.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(brand => brand.Description)
            .HasMaxLength(500);

        builder.Property(brand => brand.Created)
            .HasDefaultValueSql(Consts.DateAlgorithm)
            .IsRequired();

        builder.Property(brand => brand.Updated)
            .IsRequired(false);

        builder.HasIndex(brand => brand.Name)
            .IsUnique();
    }
}
