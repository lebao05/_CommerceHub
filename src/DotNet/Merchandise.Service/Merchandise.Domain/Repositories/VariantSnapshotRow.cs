namespace Merchandise.Domain.Repositories;

/// <summary>Read model for a variant plus the name of its owning product.</summary>
public sealed record VariantSnapshotRow(
    Guid VariantId,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    bool IsActive,
    Guid[] CategoryIds,
    decimal AvailableStock,
    VariantOptionRow[] Options);

public sealed record VariantOptionRow(string Name, string Value);
