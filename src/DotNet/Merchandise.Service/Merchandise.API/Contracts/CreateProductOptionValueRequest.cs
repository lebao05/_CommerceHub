namespace Merchandise.API.Contracts;

/// <summary>Request body for creating a product option value.</summary>
public sealed record CreateProductOptionValueRequest(string Value, decimal? Price);
