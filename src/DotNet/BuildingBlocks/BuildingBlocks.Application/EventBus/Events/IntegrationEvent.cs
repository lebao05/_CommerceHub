using System.Text.Json.Serialization;
using MediatR;

namespace BuildingBlocks.Application.EventBus.Events;

public record IntegrationEvent : INotification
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