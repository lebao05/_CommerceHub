using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Order.Infrastructure.Persistence;

public sealed class OrderDbContextFactory : IDesignTimeDbContextFactory<OrderDbContext>
{
    public OrderDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
        var connectionString = configuration.GetConnectionString("OrderDb")
            ?? throw new InvalidOperationException(
                "Set the ConnectionStrings:OrderDb configuration value before using EF Core tools.");

        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsAssembly(typeof(OrderDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention()
            .Options;

        return new OrderDbContext(options);
    }
}
