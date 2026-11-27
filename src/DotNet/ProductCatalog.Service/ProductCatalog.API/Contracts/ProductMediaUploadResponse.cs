namespace ProductCatalog.API.Contracts;

/// <summary>Details of media uploaded for a product, including its display position.</summary>
public sealed record ProductMediaUploadResponse(
    Guid ProductId,
    Guid Id,
    string MediaType,
    string StorageKey,
    string FileName,
    string ContentType,
    long SizeBytes,
    int DisplayOrder);
