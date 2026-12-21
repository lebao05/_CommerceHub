using Customer.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

namespace Customer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CustomerDb")
            ?? throw new InvalidOperationException("ConnectionStrings:CustomerDb is required.");
        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<CustomerStore>();
        services.AddSingleton<ICustomerRepository>(provider => provider.GetRequiredService<CustomerStore>());
        if (configuration.GetValue<bool>("InitializeDatabase"))
            services.AddHostedService<CustomerDatabaseInitializer>();
        return services;
    }
}

internal sealed class CustomerDatabaseInitializer(CustomerStore store) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => store.InitializeAsync(cancellationToken);
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
