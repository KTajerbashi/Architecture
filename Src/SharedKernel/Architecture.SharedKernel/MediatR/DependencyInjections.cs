using System.Reflection;
using Architecture.SharedKernel.MediatR.Behaviors;
using FluentValidation;

namespace Architecture.SharedKernel.MediatR;

public static class DependencyInjections
{
    public static IServiceCollection AddMediatRPattern(this IServiceCollection services, params Assembly[] assemblies)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(assemblies);

            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(PerformanceBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssemblies(assemblies);

        // Scrutor
        services.Scan(scan => scan
            .FromAssemblies(assemblies)
            .AddClasses(classes => classes.Where(IsHandler))
            .As(type => type.GetInterfaces().Where(IsHandlerInterface))
            .WithScopedLifetime()
        );


        return services;
    }

    private static bool IsHandler(Type type)
    {
        return type.GetInterfaces().Any(IsHandlerInterface);
    }
    private static bool IsHandlerInterface(Type type)
    {
        if (!type.IsGenericType)
            return false;

        var definition = type.GetGenericTypeDefinition();

        return definition == typeof(ICommandHandler<>) ||
               definition == typeof(ICommandHandler<,>) ||
               definition == typeof(IQueryHandler<,>);
    }
}
