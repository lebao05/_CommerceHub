namespace Merchandise.Application.Queries;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Slug,
    Guid CategoryId,
    IReadOnlyList<Guid> CategoryIds,
    Guid? BrandId,
    string? Description,
    string Status,
    bool IsFeatured,
    IReadOnlyList<ProductOptionDto> Options,
    IReadOnlyList<ProductMediaDto> Media,
    IReadOnlyList<ProductVariantDto> Variants);

public sealed record ProductOptionDto(
    Guid Id,
    string Name,
    IReadOnlyList<ProductOptionValueDto> Values);

public sealed record ProductOptionValueDto(Guid Id, string Value, decimal? Price);
public sealed record ProductVariantDto(Guid Id, decimal Price, bool IsActive, IReadOnlyList<Guid> OptionValueIds);
