namespace Merchandise.API.Contracts;

/// <summary>Request body for updating a product option value.</summary>
public sealed record UpdateProductOptionValueRequest(string Value, decimal? Price);
