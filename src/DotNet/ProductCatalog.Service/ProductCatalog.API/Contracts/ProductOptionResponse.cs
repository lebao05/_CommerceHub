namespace ProductCatalog.API.Contracts;

/// <summary>A product option returned by the API.</summary>
public sealed record ProductOptionResponse(Guid Id, Guid ProductId, string Name);
