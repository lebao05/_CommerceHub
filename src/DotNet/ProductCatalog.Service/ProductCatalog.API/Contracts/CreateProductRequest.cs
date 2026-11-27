namespace ProductCatalog.API.Contracts;

/// <summary>
/// Request body for creating a product. Use <see cref="CategoryIds"/> for multiple categories;
/// <see cref="CategoryId"/> remains supported and is treated as the primary category.
/// </summary>
public sealed record CreateProductRequest(
    string Name,
    string Slug,
    Guid? CategoryId = null,
    string? Description = null,
    IReadOnlyList<Guid>? CategoryIds = null,
    Guid? BrandId = null);
