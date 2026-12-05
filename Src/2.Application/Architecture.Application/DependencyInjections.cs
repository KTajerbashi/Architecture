
using System.Reflection;

namespace Architecture.Application;

public static class DependencyInjections
{
    public static IServiceCollection AddApplication(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddAutoMapper(opt =>
        {
            opt.AddMaps(assemblies);
        });

        services.AddMediatRPattern(assemblies);

        return services;
    }

}
