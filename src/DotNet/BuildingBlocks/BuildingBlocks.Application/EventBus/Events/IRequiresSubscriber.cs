namespace BuildingBlocks.Application.EventBus.Events;

// Events that advance a workflow must remain in the outbox until a queue is bound.
public interface IRequiresSubscriber
{
}
