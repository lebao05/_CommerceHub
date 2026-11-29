using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.EventBus;

public interface IEventBusBuilder
{
    public IServiceCollection Services { get; }
}