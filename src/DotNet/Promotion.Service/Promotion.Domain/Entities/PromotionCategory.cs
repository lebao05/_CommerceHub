using BuildingBlocks.Core.Domain;
namespace Promotion.Domain.Entities;
public sealed class PromotionCategory : EntityBase
{
    public Guid PromotionId { get; private set; }
    public Guid CategoryId { get; private set; }
    private PromotionCategory() { }
    internal PromotionCategory(Guid promotionId, Guid categoryId) { PromotionId = promotionId; CategoryId = categoryId; }
}
