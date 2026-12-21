namespace Merchandise.Domain.Entities;

// Records the first inventory decision for an order so retries cannot change it.
public sealed class StockDecision
{
    public Guid OrderId { get; private set; }
    public bool Confirmed { get; private set; }
    public string? Reason { get; private set; }

    private StockDecision() { }

    public StockDecision(Guid orderId, bool confirmed, string? reason)
    {
        OrderId = orderId;
        Confirmed = confirmed;
        Reason = reason;
    }
}