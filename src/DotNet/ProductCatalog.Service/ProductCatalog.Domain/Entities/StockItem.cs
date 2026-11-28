using BuildingBlocks.Core.Domain;

namespace ProductCatalog.Domain.Entities;

public class StockItem : EntityBase
{
    public Guid VariantId { get; private set; }
    public decimal OnHand { get; private set; }
    public decimal Reserved { get; private set; }
    public decimal? ReorderPoint { get; private set; }
    public string UpdatedBy { get; private set; } = "system";

    private StockItem() { }

    public static StockItem Create(
        Guid variantId,
        decimal onHand = 0,
        decimal? reorderPoint = null,
        string updatedBy = "system")
    {
        if (variantId == Guid.Empty)
        {
            throw new ArgumentException("A variant is required.", nameof(variantId));
        }

        if (onHand < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(onHand), "On-hand stock cannot be negative.");
        }

        if (reorderPoint < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reorderPoint), "The reorder point cannot be negative.");
        }

        var item = new StockItem
        {
            VariantId = variantId,
            OnHand = onHand,
            ReorderPoint = reorderPoint
        };
        item.SetUpdatedBy(updatedBy);
        item.Updated = DateTime.UtcNow;
        return item;
    }

    public decimal Available => OnHand - Reserved;

    public void Receive(decimal quantity, string updatedBy)
    {
        EnsurePositive(quantity, nameof(quantity));
        OnHand += quantity;
        Touch(updatedBy);
    }

    public void Adjust(decimal countedQuantity, string updatedBy)
    {
        if (countedQuantity < Reserved)
        {
            throw new InvalidOperationException("On-hand stock cannot be adjusted below the reserved quantity.");
        }

        if (countedQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(countedQuantity), "On-hand stock cannot be negative.");
        }

        OnHand = countedQuantity;
        Touch(updatedBy);
    }

    public void Reserve(decimal quantity, string updatedBy)
    {
        EnsurePositive(quantity, nameof(quantity));
        if (quantity > Available)
        {
            throw new InvalidOperationException("The requested quantity exceeds available stock.");
        }

        Reserved += quantity;
        Touch(updatedBy);
    }

    public void Release(decimal quantity, string updatedBy)
    {
        EnsurePositive(quantity, nameof(quantity));
        if (quantity > Reserved)
        {
            throw new InvalidOperationException("The requested quantity exceeds reserved stock.");
        }

        Reserved -= quantity;
        Touch(updatedBy);
    }

    public void Ship(decimal quantity, string updatedBy)
    {
        EnsurePositive(quantity, nameof(quantity));
        if (quantity > Reserved)
        {
            throw new InvalidOperationException("The shipped quantity exceeds reserved stock.");
        }

        OnHand -= quantity;
        Reserved -= quantity;
        Touch(updatedBy);
    }

    public void SetReorderPoint(decimal? reorderPoint)
    {
        if (reorderPoint < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(reorderPoint), "The reorder point cannot be negative.");
        }

        ReorderPoint = reorderPoint;
        Updated = DateTime.UtcNow;
    }

    private void Touch(string updatedBy)
    {
        SetUpdatedBy(updatedBy);
        Updated = DateTime.UtcNow;
    }

    private void SetUpdatedBy(string updatedBy)
    {
        if (string.IsNullOrWhiteSpace(updatedBy))
        {
            throw new ArgumentException("An updater is required.", nameof(updatedBy));
        }

        if (updatedBy.Length > 64)
        {
            throw new ArgumentException("The updater cannot exceed 64 characters.", nameof(updatedBy));
        }

        UpdatedBy = updatedBy;
    }

    private static void EnsurePositive(decimal quantity, string parameterName)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, "The quantity must be greater than zero.");
        }
    }
}
