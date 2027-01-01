using BuildingBlocks.Core.Domain;

namespace Merchandise.Infrastructure.Eventing;

public sealed class StockCheckedDomainEvent : EventBase
{
    public Guid OrderId { get; }
    public bool Confirmed { get; }
    public string? Reason { get; }

    public StockCheckedDomainEvent(Guid orderId, bool confirmed, string? reason)
    {
        OrderId = orderId;
        Confirmed = confirmed;
        Reason = reason;
    }
}
