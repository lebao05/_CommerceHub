using BuildingBlocks.Core.Domain;

namespace Promotion.Domain.Entities;

public sealed class Promotion : EntityRootBase
{
    public string Name { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public string DiscountType { get; private set; } = string.Empty;
    public decimal DiscountValue { get; private set; }
    public decimal? MinimumOrderAmount { get; private set; }
    public decimal? MaximumDiscountAmount { get; private set; }
    public int? TotalUsageLimit { get; private set; }
    private readonly List<PromotionCategory> _categories = [];
    private readonly List<PromotionProduct> _products = [];
    public IReadOnlyCollection<PromotionCategory> Categories => _categories.AsReadOnly();
    public IReadOnlyCollection<PromotionProduct> Products => _products.AsReadOnly();
    public Guid[] CategoryIds => _categories.Select(link => link.CategoryId).ToArray();
    public string Code { get; private set; } = string.Empty;
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }
    public bool Active { get; private set; }
    public Guid[] ProductIds => _products.Select(link => link.ProductId).ToArray();

    private Promotion() { }
    public Promotion(Guid id, string name, string type, string discountType, decimal discountValue,
        decimal? minimumOrderAmount, decimal? maximumDiscountAmount, int? totalUsageLimit,
        Guid[] categoryIds, string code, DateTime startAt, DateTime endAt, bool active, Guid[]? productIds = null)
    {
        Id = id; Name = name; Type = type; DiscountType = discountType; DiscountValue = discountValue;
        MinimumOrderAmount = minimumOrderAmount; MaximumDiscountAmount = maximumDiscountAmount;
        TotalUsageLimit = totalUsageLimit; Code = code;
        StartAt = startAt; EndAt = endAt; Active = active;
        foreach (var categoryId in categoryIds ?? []) _categories.Add(new PromotionCategory(id, categoryId));
        foreach (var productId in productIds ?? []) _products.Add(new PromotionProduct(id, productId));
    }

    public void SetActive(bool active)
    {
        if (Active == active) return;
        Active = active;
        Updated = DateTime.UtcNow;
    }

    public void UpdateDetails(Promotion value)
    {
        Name = value.Name; Type = value.Type; DiscountType = value.DiscountType; DiscountValue = value.DiscountValue;
        MinimumOrderAmount = value.MinimumOrderAmount; MaximumDiscountAmount = value.MaximumDiscountAmount;
        TotalUsageLimit = value.TotalUsageLimit; Code = value.Code; StartAt = value.StartAt; EndAt = value.EndAt;
        Active = value.Active; SetTargets(value.CategoryIds, value.ProductIds);
    }

    public void SetTargets(IEnumerable<Guid> categoryIds, IEnumerable<Guid> productIds)
    {
        _categories.Clear(); _products.Clear();
        foreach (var id in categoryIds.Distinct()) _categories.Add(new PromotionCategory(Id, id));
        foreach (var id in productIds.Distinct()) _products.Add(new PromotionProduct(Id, id));
        Updated = DateTime.UtcNow;
    }
}
