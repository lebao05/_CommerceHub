namespace BuildingBlocks.Core.Domain;

public interface IScheduledDomainEvent
{
    DateTime DueAt { get; }
}