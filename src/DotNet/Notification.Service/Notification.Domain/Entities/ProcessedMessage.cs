namespace Notification.Domain.Entities;

public class ProcessedMessage
{
    public Guid EventId { get; private set; }
    public string Consumer { get; private set; } = string.Empty;
    public DateTime ProcessedAt { get; private set; }

    private ProcessedMessage() { }

    public static ProcessedMessage Create(Guid eventId, string consumer)
    {
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("An event id is required.", nameof(eventId));
        }

        if (string.IsNullOrWhiteSpace(consumer))
        {
            throw new ArgumentException("A consumer name is required.", nameof(consumer));
        }

        return new ProcessedMessage
        {
            EventId = eventId,
            Consumer = consumer.Trim(),
            ProcessedAt = DateTime.UtcNow
        };
    }
}
