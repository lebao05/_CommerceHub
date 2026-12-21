using BuildingBlocks.Core.Domain;

namespace Merchandise.Domain.Entities;

public class ProductOptionValue : EntityBase
{
    public Guid ProductOptionId { get; private set; }
    public string Value { get; private set; }
    public decimal? Price { get; private set; }

    private ProductOptionValue() { }

    public static ProductOptionValue Create(
        Guid productOptionId,
        string value,
        decimal? price = null)
    {
        var optionValue = new ProductOptionValue
        {
            ProductOptionId = productOptionId,
            Value = value,
            Price = ValidatePrice(price)
        };
        return optionValue;
    }

    public void UpdateValue(string value)
    {
        Value = value;
        Updated = DateTime.UtcNow;
    }

    public void UpdatePrice(decimal price)
    {
        Price = ValidatePrice(price);
        Updated = DateTime.UtcNow;
    }

    private static decimal? ValidatePrice(decimal? price)
    {
        if (price is < 0) throw new ArgumentOutOfRangeException(nameof(price), "Option value price cannot be negative.");
        return price;
    }
}
