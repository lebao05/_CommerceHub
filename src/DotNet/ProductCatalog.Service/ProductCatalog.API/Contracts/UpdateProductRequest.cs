namespace ProductCatalog.API.Contracts;

/// <summary>Request body for updating a product's basic information.</summary>
public sealed record UpdateProductRequest(
    string Name,
    string Slug,
    Guid CategoryId,
    string? Description = null);
