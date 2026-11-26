namespace ProductCatalog.API.Contracts;

/// <summary>Request body for creating a product.</summary>
public sealed record CreateProductRequest(
    string Name,
    string Slug,
    Guid CategoryId,
    string? Description = null);
