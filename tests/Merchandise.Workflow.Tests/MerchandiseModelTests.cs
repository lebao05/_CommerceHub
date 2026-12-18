using Merchandise.Domain.Entities;
using Merchandise.Infrastructure.Persistence;
using Merchandise.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Merchandise.Workflow.Tests;

public sealed class MerchandiseModelTests
{
    [Fact]
    public void VariantAndStockMappingsCanGenerateSqlWithoutConnecting()
    {
        var options = new DbContextOptionsBuilder<MerchandiseDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused")
            .UseSnakeCaseNamingConvention().Options;
        using var db = new MerchandiseDbContext(options);
        var sql = db.Database.GenerateCreateScript();
        Assert.Contains("product_variant_options", sql);
        Assert.Contains("stock_items", sql);
        var query = db.Products.Where(product =>
            product.Variants.Any(variant => variant.Options.Count == product.Options.Count &&
                product.Options.All(option => option.Values.Any(value =>
                    variant.Options.Any(link => link.OptionValueId == value.Id)))));
        Assert.Contains("SELECT", query.ToQueryString());
    }

    [Fact]
    public void CartVariantLookupTranslatesToSql()
    {
        var options = new DbContextOptionsBuilder<MerchandiseDbContext>()
            .UseNpgsql("Host=localhost;Database=unused;Username=unused")
            .UseSnakeCaseNamingConvention().Options;
        using var db = new MerchandiseDbContext(options);
        var sql = ProductRepository.BuildVariantSnapshotsQuery(db, [Guid.NewGuid()]).ToQueryString();
        Assert.Contains("stock_items", sql);
        Assert.Contains("product_variant_options", sql);
    }
}
