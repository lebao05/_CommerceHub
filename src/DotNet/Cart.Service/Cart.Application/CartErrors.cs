using BuildingBlocks.Core.Domain.Shared;

namespace Cart.Application;

public static class CartErrors
{
    public static readonly Error InvalidInput = new("Cart.InvalidInput", "The variant, quantity, or cart size is invalid.");
    public static readonly Error VariantNotFound = new("Cart.Variant.NotFound", "The variant is unavailable.");
    public static readonly Error InsufficientStock = new("Cart.InsufficientStockConflict", "There is not enough stock for this quantity.");
    public static readonly Error ItemNotFound = new("Cart.Item.NotFound", "The cart item was not found.");
    public static readonly Error ConcurrentChange = new("Cart.ConcurrentChangeConflict", "The cart changed concurrently. Retry the request.");
}
