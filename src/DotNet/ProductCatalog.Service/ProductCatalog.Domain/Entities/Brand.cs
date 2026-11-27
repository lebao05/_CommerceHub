using BuildingBlocks.Core.Domain;

namespace ProductCatalog.Domain.Entities;

public class Brand : EntityRootBase
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    private Brand() { }

    public static Brand Create(string name, string? description = null)
    {
        var brand = new Brand
        {
            Name = name,
            Description = description
        };
        brand.Updated = DateTime.UtcNow;
        return brand;
    }
}
