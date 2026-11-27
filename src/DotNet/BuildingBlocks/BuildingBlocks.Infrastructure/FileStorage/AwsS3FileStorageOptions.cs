namespace BuildingBlocks.Infrastructure.FileStorage;

public sealed class AwsS3FileStorageOptions
{
    public const string SectionName = "AwsS3FileStorage";

    public string BucketName { get; set; } = string.Empty;
    public string Region { get; set; } = "us-east-1";
    public string? ServiceUrl { get; set; }
    public bool ForcePathStyle { get; set; }
}
