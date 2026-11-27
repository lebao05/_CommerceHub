namespace ProductCatalog.Application.Queries;

/// <summary>Represents a brand returned by the catalog API.</summary>
public sealed record BrandDto(Guid Id, string Name, string? Description);
