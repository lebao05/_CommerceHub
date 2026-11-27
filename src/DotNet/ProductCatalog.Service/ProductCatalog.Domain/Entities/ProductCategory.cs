namespace ProductCatalog.Domain.Entities;

public class ProductCategory
{
    public Guid ProductId { get; private set; }
    public Guid CategoryId { get; private set; }
    public int Position { get; private set; }

    private ProductCategory()
    {
    }

    internal static ProductCategory Create(Guid productId, Guid categoryId, int position) =>
        new()
        {
            ProductId = productId,
            CategoryId = categoryId,
            Position = position
        };
}
