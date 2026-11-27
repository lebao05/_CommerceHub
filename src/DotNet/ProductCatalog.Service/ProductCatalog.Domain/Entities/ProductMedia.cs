using BuildingBlocks.Core.Domain;
using ProductCatalog.Domain.Enums;

namespace ProductCatalog.Domain.Entities;

public sealed class ProductMedia : EntityBase
{
    public Guid ProductId { get; private set; }
    public string StorageKey { get; private set; } = string.Empty;
    public string FileName { get; private set; } = string.Empty;
    public string ContentType { get; private set; } = string.Empty;
    public long SizeBytes { get; private set; }
    public ProductMediaType MediaType { get; private set; }
    public int DisplayOrder { get; private set; }

    private ProductMedia()
    {
    }

    internal static ProductMedia Create(
        Guid productId,
        string storageKey,
        string fileName,
        string contentType,
        long sizeBytes,
        ProductMediaType mediaType,
        int displayOrder)
    {
        return new ProductMedia
        {
            ProductId = productId,
            StorageKey = storageKey,
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            MediaType = mediaType,
            DisplayOrder = displayOrder
        };
    }
}
