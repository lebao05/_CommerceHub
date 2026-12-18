namespace Merchandise.API.Contracts;

public sealed record SubmitProductRequest(decimal Price);
public sealed record UpdateVariantStockRequest(decimal OnHand);
