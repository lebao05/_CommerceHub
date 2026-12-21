namespace Merchandise.API.Contracts;

/// <summary>A product option value returned by the API.</summary>
public sealed record ProductOptionValueResponse(Guid Id, Guid ProductOptionId, string Value, decimal? Price);
