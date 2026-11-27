using System.Text.Json.Serialization;

namespace BuildingBlocks.Infrastructure.EventBus.Events;

public record IntegrationEvent
{
    public IntegrationEvent()
    {
        Id = Guid.NewGuid();
        CreationDate = System.DateTime.UtcNow;
    }

    [JsonInclude]
    public Guid Id { get; set; }

    [JsonInclude]
    public System.DateTime CreationDate { get; set; }
}