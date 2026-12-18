namespace Merchandise.API.Contracts;

/// <summary>Request body for creating a product option.</summary>
public sealed record CreateProductOptionRequest(string Name, IReadOnlyList<string>? Values = null,
    string? ExistingVariantsValue = null);
