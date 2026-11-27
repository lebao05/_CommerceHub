namespace ProductCatalog.Application.Queries;

/// <summary>Product media metadata in display order.</summary>
public sealed record ProductMediaDto(
    Guid Id,
    string MediaType,
    string StorageKey,
    string FileName,
    string ContentType,
    long SizeBytes,
    int DisplayOrder);
