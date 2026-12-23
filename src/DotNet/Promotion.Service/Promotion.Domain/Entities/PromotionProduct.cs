using BuildingBlocks.Core.Domain;
namespace Promotion.Domain.Entities;
public sealed class PromotionProduct : EntityBase
{
    public Guid PromotionId { get; private set; }
    public Guid ProductId { get; private set; }
    private PromotionProduct() { }
    internal PromotionProduct(Guid promotionId, Guid productId) { PromotionId = promotionId; ProductId = productId; }
}
