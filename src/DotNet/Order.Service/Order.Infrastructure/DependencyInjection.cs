using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Order.Infrastructure.Eventing;

namespace Order.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderInfrastructure(this IServiceCollection services)
    {
        services.AddMediatR(typeof(OrderDomainEventIntegrationHandler).Assembly);
        return services;
    }
}
