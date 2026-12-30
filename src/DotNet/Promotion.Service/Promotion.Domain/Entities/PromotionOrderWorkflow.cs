using BuildingBlocks.Core.Domain;

namespace Promotion.Domain.Entities;

public sealed class PromotionOrderWorkflow : EntityRootBase
{
    public string? Decision { get; private set; }
    public string? Settlement { get; private set; }

    private PromotionOrderWorkflow() { }
    public PromotionOrderWorkflow(Guid orderId) => Id = orderId;
    public void RecordDecision(string decision) => Decision = decision;
    public void Settle(string settlement) => Settlement = settlement;
}
