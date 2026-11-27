using BuildingBlocks.Core.Domain.Shared;

namespace ProductCatalog.Domain.Errors;

public static class BrandErrors
{
    public static readonly Error NameRequired =
        new("Brand.NameRequired", "Brand name is required.");

    public static readonly Error NameTooLong =
        new("Brand.NameTooLong", "Brand name cannot exceed 120 characters.");

    public static readonly Error NameAlreadyExists =
        new("Brand.AlreadyExists", "A brand with the same name already exists.");

    public static readonly Error NotFound =
        new("Brand.NotFound", "The requested brand was not found.");
}
