namespace ProductCatalog.Application.Queries;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Slug,
    Guid CategoryId,
    string? Description,
    string Status,
    bool IsFeatured,
    IReadOnlyList<ProductOptionDto> Options);

public sealed record ProductOptionDto(
    Guid Id,
    string Name,
    IReadOnlyList<ProductOptionValueDto> Values);

public sealed record ProductOptionValueDto(Guid Id, string Value);
