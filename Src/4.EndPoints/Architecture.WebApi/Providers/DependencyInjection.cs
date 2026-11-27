using Architecture.WebApi.Providers.Hosting.Privileges;

namespace Architecture.WebApi.Providers;

public static class DependencyInjection
{
    public static IServiceCollection AddWebApiProviders(this IServiceCollection services)
    {
        services.AddSingleton<IPrivilegeScanner, PrivilegeScanner>();
        services.AddScoped<PrivilegeSyncService>();
        services.AddHostedService<PrivilegeHostService>();
        return services;
    }
}
