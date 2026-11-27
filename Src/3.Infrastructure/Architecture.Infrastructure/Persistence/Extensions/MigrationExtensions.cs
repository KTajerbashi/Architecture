using Architecture.Infrastructure.Identity.Entities;
using Architecture.Infrastructure.Persistence.InitialData;
using Microsoft.Extensions.Logging;

namespace Architecture.Infrastructure.Persistence.Extensions;

public static class MigrationExtensions
{
    public static async Task ApplyMigrationAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();

        var services = scope.ServiceProvider;
        var logger = services.GetRequiredService<ILogger<DatabaseContext>>();
        var context = services.GetRequiredService<DatabaseContext>();
        var userManager = services.GetRequiredService<UserManager<UserEntity>>();
        var roleManager = services.GetRequiredService<RoleManager<RoleEntity>>();

        try
        {
            logger.LogInformation("Applying database migrations...");

            await context.Database.MigrateAsync(cancellationToken);

            logger.LogInformation("Database migrations applied successfully.");

            await InitialSeedData.SeedAsync(context, userManager, roleManager, cancellationToken);

            logger.LogInformation("Initial seed data completed successfully.");
        }
        catch (Exception exception)
        {
            logger.LogCritical(exception, "Database initialization failed.");

            throw;
        }
    }
}
