using Amazon;
using Amazon.S3;
using BuildingBlocks.Application.FileStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Infrastructure.FileStorage;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAwsS3FileStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(AwsS3FileStorageOptions.SectionName);
        var configuredOptions = new AwsS3FileStorageOptions();
        section.Bind(configuredOptions);

        if (string.IsNullOrWhiteSpace(configuredOptions.BucketName))
        {
            throw new InvalidOperationException(
                $"Configuration value '{AwsS3FileStorageOptions.SectionName}:BucketName' is required.");
        }

        if (string.IsNullOrWhiteSpace(configuredOptions.Region))
        {
            throw new InvalidOperationException(
                $"Configuration value '{AwsS3FileStorageOptions.SectionName}:Region' is required.");
        }

        services.Configure<AwsS3FileStorageOptions>(section);

        services.TryAddSingleton<IAmazonS3>(serviceProvider =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<AwsS3FileStorageOptions>>()
                .Value;
            var clientConfig = new AmazonS3Config
            {
                RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region)
            };

            if (!string.IsNullOrWhiteSpace(options.ServiceUrl))
            {
                clientConfig.ServiceURL = options.ServiceUrl;
                clientConfig.ForcePathStyle = options.ForcePathStyle;
            }

            return new AmazonS3Client(clientConfig);
        });

        services.TryAddSingleton<IFileStorage, AwsS3FileStorage>();
        return services;
    }
}
