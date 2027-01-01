namespace Cart.API.Contracts;

public sealed record AddCartItemRequest(Guid VariantId, int Quantity);
