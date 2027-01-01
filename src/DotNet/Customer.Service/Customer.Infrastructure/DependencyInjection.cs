using Customer.Application.Abstractions;
using Customer.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Customer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CustomerDb")
            ?? throw new InvalidOperationException("ConnectionStrings:CustomerDb is required.");
        services.AddDbContext<CustomerDbContext>(options => options.UseNpgsql(connectionString));
        services.AddUnitOfWork<CustomerDbContext>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        if (configuration.GetValue<bool>("InitializeDatabase"))
            services.AddHostedService<CustomerDatabaseInitializer>();
        return services;
    }
}

internal sealed class CustomerDatabaseInitializer(IServiceScopeFactory scopes) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<CustomerDbContext>().Database.EnsureCreatedAsync(cancellationToken);
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
