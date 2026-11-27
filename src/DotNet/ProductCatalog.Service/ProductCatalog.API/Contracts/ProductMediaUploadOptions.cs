namespace ProductCatalog.API.Contracts;

public sealed class ProductMediaUploadOptions
{
    public const string SectionName = "ProductMediaUpload";

    public long ImageMaxBytes { get; set; } = 10 * 1024 * 1024;
    public long VideoMaxBytes { get; set; } = 100 * 1024 * 1024;
    public IReadOnlyList<string> AllowedImageContentTypes { get; set; } =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
        "image/gif"
    ];
    public IReadOnlyList<string> AllowedVideoContentTypes { get; set; } =
    [
        "video/mp4",
        "video/webm",
        "video/quicktime"
    ];
}
