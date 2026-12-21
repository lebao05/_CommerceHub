using Content.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

namespace Content.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddContentInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ContentDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ContentDb is required.");
        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
        services.AddSingleton<CampaignRepository>();
        services.AddSingleton<ICampaignRepository>(provider => provider.GetRequiredService<CampaignRepository>());
        if (configuration.GetValue<bool>("InitializeDatabase"))
            services.AddHostedService<ContentDatabaseInitializer>();
        return services;
    }
}

internal sealed class ContentDatabaseInitializer(CampaignRepository repository) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken) => repository.InitializeAsync(cancellationToken);
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
