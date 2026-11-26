namespace ProductCatalog.API.Contracts;

/// <summary>Request body for updating a category.</summary>
public sealed record UpdateCategoryRequest(
    string Name,
    string? Description,
    bool IsActive);
