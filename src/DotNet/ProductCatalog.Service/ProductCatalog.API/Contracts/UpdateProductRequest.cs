namespace ProductCatalog.API.Contracts;

/// <summary>
/// Request body for updating a product's basic information. Use <see cref="CategoryIds"/> for
/// multiple categories; <see cref="CategoryId"/> remains supported and is treated as the primary category.
/// </summary>
public sealed record UpdateProductRequest(
    string Name,
    string Slug,
    Guid? CategoryId = null,
    string? Description = null,
    IReadOnlyList<Guid>? CategoryIds = null,
    Guid? BrandId = null,
    bool ClearBrand = false);
