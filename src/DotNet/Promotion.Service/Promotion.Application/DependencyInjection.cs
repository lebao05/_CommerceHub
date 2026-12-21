using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Promotion.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPromotionApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        return services;
    }
}
