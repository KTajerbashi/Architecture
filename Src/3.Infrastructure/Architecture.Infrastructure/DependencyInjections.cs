using Architecture.Infrastructure.ContextUser;
using Architecture.Infrastructure.Identity.Entities;
using Architecture.Infrastructure.Persistence;
using Architecture.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Architecture.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Database connection string was not found.");

        // 1. Register interceptor in DI (Scoped, consistent with DbContext lifecycle)
        services.AddScoped<AuditSaveChangesInterceptor>();

        services.AddDbContext<DatabaseContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString)
                   // 2. Resolve from sp instead of new
                   .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>())
                   .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        });

        services.AddOptions<SystemAuditOptions>()
            .Bind(configuration.GetSection("Audit"))
            .Validate(o => o.SystemUserRoleId != Guid.Empty, "SystemUserRoleId must be configured.")
            .ValidateOnStart();

        Console.WriteLine(typeof(UserEntity).BaseType);
        Console.WriteLine(typeof(UserLoginEntity).BaseType);
        Console.WriteLine(typeof(UserLoginEntity).GetConstructor(Type.EmptyTypes) is not null);
        services
            .AddIdentity<UserEntity, RoleEntity>()
            .AddEntityFrameworkStores<DatabaseContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
