using BuildingBlocks.Core.Domain.Shared;

namespace Merchandise.Domain.Errors;

public static class ProductOptionErrors
{
    public static readonly Error ProductNotFound =
        new("ProductOption.ProductNotFound", "The requested product was not found.");

    public static readonly Error OptionNotFound =
        new("ProductOption.OptionNotFound", "The requested product option was not found.");

    public static readonly Error ValueNotFound =
        new("ProductOption.ValueNotFound", "The requested product option value was not found.");

    public static readonly Error NameRequired =
        new("ProductOption.NameRequired", "Product option name is required.");

    public static readonly Error NameTooLong =
        new("ProductOption.NameTooLong", "Product option name must not exceed 100 characters.");

    public static readonly Error OptionNameAlreadyExists =
        new("ProductOption.OptionNameAlreadyExists", "An option with the same name already exists for this product.");

    public static readonly Error MaximumOptionsConflict =
        new("ProductOption.MaximumOptionsConflict", "A product cannot have more than three options.");

    public static readonly Error ValueRequired =
        new("ProductOption.ValueRequired", "Product option value is required.");

    public static readonly Error ValueTooLong =
        new("ProductOption.ValueTooLong", "Product option value must not exceed 100 characters.");

    public static readonly Error InvalidPrice =
        new("ProductOption.InvalidPrice", "Option value price must be zero or greater.");

    public static readonly Error ValueAlreadyExists =
        new("ProductOption.ValueAlreadyExists", "The same value already exists for this option.");

    public static readonly Error ValueInUseConflict =
        new("ProductOption.ValueInUseConflict", "The option value cannot be deleted because it is used by a product variant.");

    public static readonly Error OptionInUseConflict =
        new("ProductOption.OptionInUseConflict", "The option cannot be deleted because one or more of its values are used by a product variant.");
}
