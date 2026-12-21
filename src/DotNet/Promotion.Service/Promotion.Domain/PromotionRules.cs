namespace Promotion.Domain;

public sealed record PromotionRule(
    Guid Id, string Name, string Type, string DiscountType, decimal DiscountValue,
    decimal? MinimumOrderAmount, decimal? MaximumDiscountAmount, int? TotalUsageLimit,
    Guid[] CategoryIds, string? Code, DateTime StartAt, DateTime EndAt, bool Active,
    Guid[]? ProductIds = null);

public sealed record PromotionLine(Guid ProductId, decimal UnitPrice, decimal Quantity, Guid[] CategoryIds);

public static class PromotionRules
{
    public static decimal Calculate(PromotionRule rule, IReadOnlyList<PromotionLine> lines, DateTime now)
    {
        if (!rule.Active || now < rule.StartAt || now >= rule.EndAt || lines.Count == 0 ||
            lines.Any(line => line.UnitPrice < 0 || line.Quantity <= 0)) return 0;
        var subtotal = lines.Sum(line => line.UnitPrice * line.Quantity);
        if (subtotal < (rule.MinimumOrderAmount ?? 0)) return 0;
        var products = rule.ProductIds ?? [];
        var eligible = lines.Where(line =>
            (products.Length == 0 || products.Contains(line.ProductId)) &&
            (rule.CategoryIds.Length == 0 || line.CategoryIds.Intersect(rule.CategoryIds).Any()))
            .Sum(line => line.UnitPrice * line.Quantity);
        var discount = rule.DiscountType switch
        {
            "percentage" => eligible * rule.DiscountValue / 100,
            "fixed_amount" => rule.DiscountValue,
            _ => 0
        };
        return decimal.Floor(Math.Clamp(discount, 0, Math.Min(eligible,
            rule.MaximumDiscountAmount ?? decimal.MaxValue)));
    }

    public static bool IsValid(PromotionRule rule) =>
        !string.IsNullOrWhiteSpace(rule.Name) && rule.Name.Length <= 160 &&
        rule.Type is "coupon" or "automatic" or "flash_sale" &&
        rule.DiscountType is "percentage" or "fixed_amount" && rule.DiscountValue > 0 &&
        (rule.DiscountType != "percentage" || rule.DiscountValue <= 100) &&
        (rule.MinimumOrderAmount is null or >= 0) && (rule.MaximumDiscountAmount is null or > 0) &&
        (rule.TotalUsageLimit is null or > 0) && rule.EndAt > rule.StartAt &&
        (rule.ProductIds ?? []).All(id => id != Guid.Empty) &&
        rule.CategoryIds.All(id => id != Guid.Empty) &&
        rule.StartAt.Kind == DateTimeKind.Utc && rule.EndAt.Kind == DateTimeKind.Utc &&
        (rule.Type == "coupon" ? !string.IsNullOrWhiteSpace(rule.Code) && rule.Code.Length <= 64 : rule.Code is null);
}
