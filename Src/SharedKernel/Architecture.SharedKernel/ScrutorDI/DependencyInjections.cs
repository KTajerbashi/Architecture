
using System.Reflection;

namespace Architecture.SharedKernel.ScrutorDI;

public static class DependencyInjections
{
    public static IServiceCollection AddScrutorProvider(this IServiceCollection services,
        Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assemblies);

        if (assemblies.Length == 0)
        {
            throw new ArgumentException(
                "At least one assembly must be provided.",
                nameof(assemblies));
        }

        assemblies = assemblies
            .Distinct()
            .ToArray();

        ValidateLifetimeMarkers(assemblies);

        services.Scan(scan => scan
            .FromAssemblies(assemblies)

            // Scoped
            .AddClasses(classes =>
                classes.AssignableTo<IScopeLifetime>())
            .AsImplementedInterfaces(IsServiceInterface)
            .WithScopedLifetime()

            // Singleton
            .AddClasses(classes =>
                classes.AssignableTo<ISingletoneLifetime>())
            .AsImplementedInterfaces(IsServiceInterface)
            .WithSingletonLifetime()

            // Transient
            .AddClasses(classes =>
                classes.AssignableTo<ITransientLifetime>())
            .AsImplementedInterfaces(IsServiceInterface)
            .WithTransientLifetime()
        );

        return services;
    }

    private static bool IsServiceInterface(Type type)
    {
        return type != typeof(IScopeLifetime)
            && type != typeof(ISingletoneLifetime)
            && type != typeof(ITransientLifetime);
    }

    private static void ValidateLifetimeMarkers(
        Assembly[] assemblies)
    {
        var lifetimeMarkers = new[]
        {
            typeof(IScopeLifetime),
            typeof(ISingletoneLifetime),
            typeof(ITransientLifetime)
        };

        var invalidTypes = assemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !type.ContainsGenericParameters &&
                (type.IsPublic || type.IsNestedPublic))
            .Where(type =>
                lifetimeMarkers.Count(marker =>
                    marker.IsAssignableFrom(type)) > 1)
            .ToArray();

        if (invalidTypes.Length > 0)
        {
            var names = string.Join(
                Environment.NewLine,
                invalidTypes.Select(type => type.FullName));

            throw new InvalidOperationException(
                $"The following classes implement multiple lifetime markers:{Environment.NewLine}{names}");
        }
    }
}
