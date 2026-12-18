namespace Merchandise.API.Contracts;

/// <summary>Request body for creating a product option.</summary>
public sealed record CreateProductOptionRequest(string Name, IReadOnlyList<ProductOptionValueInputRequest>? Values = null,
    string? ExistingVariantsValue = null);

public sealed record ProductOptionValueInputRequest(string Value, decimal? Price);
