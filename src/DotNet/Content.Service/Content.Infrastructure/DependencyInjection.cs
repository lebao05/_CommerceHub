using Content.Application.Abstractions;
using Content.Domain;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Content.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Infrastructure.EfCore;

namespace Content.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddContentInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ContentDb")
            ?? throw new InvalidOperationException("ConnectionStrings:ContentDb is required.");
        services.AddDbContext<ContentDbContext>(options => options.UseNpgsql(connectionString));
        services.AddUnitOfWork<ContentDbContext>();
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        if (configuration.GetValue<bool>("InitializeDatabase")) services.AddHostedService<ContentDatabaseInitializer>();
        return services;
    }
}

internal sealed class ContentDatabaseInitializer(IServiceScopeFactory scopes) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ContentDbContext>().Database.MigrateAsync(cancellationToken);
    }
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

