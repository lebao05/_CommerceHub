namespace ProductCatalog.API.Contracts;

/// <summary>Request body for creating a category.</summary>
public sealed record CreateCategoryRequest(
    string Name,
    Guid? ParentId,
    string? Description,
    bool IsActive = true);
