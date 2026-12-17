using System.Text.Json;
using System.Text.Json.Serialization;
using BuildingBlocks.Core.Domain;

namespace BuildingBlocks.Infrastructure.Outbox;

public sealed class OutboxMessage
{
    private static readonly JsonSerializerOptions EventJsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    private OutboxMessage()
    {
    }

    private OutboxMessage(string messageType, string payload)
    {
        Id = Guid.NewGuid();
        MessageType = messageType;
        Payload = payload;
        Headers = "{}";
        CreatedAt = global::System.DateTime.UtcNow;
        NextAttemptAt = CreatedAt;
    }

    public Guid Id { get; private set; }
    public string MessageType { get; private set; } = null!;
    public string Payload { get; private set; } = null!;
    public string Headers { get; private set; } = "{}";
    public global::System.DateTime CreatedAt { get; private set; }
    public global::System.DateTime? PublishedAt { get; private set; }
    public int Attempts { get; private set; }
    public global::System.DateTime NextAttemptAt { get; private set; }

    public static OutboxMessage FromDomainEvent(EventBase domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        var eventType = domainEvent.GetType();
        var messageType = eventType.AssemblyQualifiedName
            ?? throw new InvalidOperationException(
                $"Domain event type '{eventType.FullName}' has no assembly-qualified name.");

        var message = new OutboxMessage(
            messageType,
            JsonSerializer.Serialize(domainEvent, eventType, EventJsonOptions));
        if (domainEvent is IScheduledDomainEvent scheduled)
            message.NextAttemptAt = scheduled.DueAt;
        return message;
    }

    public EventBase DeserializeDomainEvent()
    {
        var eventType = Type.GetType(MessageType, throwOnError: true)!;
        if (!typeof(EventBase).IsAssignableFrom(eventType))
        {
            throw new InvalidOperationException(
                $"Outbox message '{Id}' has unsupported event type '{eventType.FullName}'.");
        }

        return JsonSerializer.Deserialize(Payload, eventType, EventJsonOptions) as EventBase
            ?? throw new InvalidOperationException(
                $"Outbox message '{Id}' could not be deserialized as '{eventType.FullName}'.");
    }

    public void MarkPublished(global::System.DateTime publishedAt)
    {
        PublishedAt = publishedAt;
    }

    public void ScheduleRetry(global::System.DateTime nextAttemptAt)
    {
        Attempts++;
        NextAttemptAt = nextAttemptAt;
    }
}
