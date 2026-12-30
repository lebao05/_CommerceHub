using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Promotion.Infrastructure.Persistence;

public sealed class PromotionDbContextFactory : IDesignTimeDbContextFactory<PromotionDbContext>
{
    public PromotionDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PromotionDbContext>()
            .UseNpgsql("Host=localhost;Database=promotiondb;Username=admin;Password=design-time")
            .Options;
        return new PromotionDbContext(options);
    }
}
