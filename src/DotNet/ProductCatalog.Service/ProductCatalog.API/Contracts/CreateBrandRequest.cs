using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.API.Contracts;

/// <summary>Payload for creating a product brand.</summary>
public sealed record CreateBrandRequest
{
    /// <summary>The brand's display name.</summary>
    [Required, MaxLength(120)]
    public required string Name { get; init; }

    /// <summary>An optional description of the brand.</summary>
    [MaxLength(500)]
    public string? Description { get; init; }
}
