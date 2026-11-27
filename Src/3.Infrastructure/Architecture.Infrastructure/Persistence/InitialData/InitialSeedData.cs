
using Architecture.Domain.Aggregates.Security;
using Architecture.Domain.Aggregates.Setting;
using Architecture.Infrastructure.Identity.Entities;

namespace Architecture.Infrastructure.Persistence.InitialData;

public static class InitialSeedData
{
    private const string AdminUserName = "Admin";
    private const string AdminEmail = "admin@admin.com";
    private const string AdminRoleName = "SystemAdmin";

    public static async Task SeedAsync(
        DatabaseContext context,
        UserManager<UserEntity> userManager,
        RoleManager<RoleEntity> roleManager,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(userManager);
        ArgumentNullException.ThrowIfNull(roleManager);

        await using var transaction =
            await context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            await SeedSecurityDataAsync(
                context,
                userManager,
                roleManager,
                cancellationToken);

            await SeedApplicationDataAsync(
                context,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static async Task SeedSecurityDataAsync(
        DatabaseContext context,
        UserManager<UserEntity> userManager,
        RoleManager<RoleEntity> roleManager,
        CancellationToken cancellationToken)
    {
        // 1. User

        var user = await userManager.FindByNameAsync(AdminUserName);

        if (user is null)
        {
            user = UserEntity.Create(
                firstName: "Admin",
                lastName: "Admin",
                nationalCode: "Admin",
                userName: AdminUserName,
                email: AdminEmail,
                phoneNumber: "0123456789"
            );

            var userResult = await userManager.CreateAsync(
                user,
                "@Admin123");

            EnsureSucceeded(userResult, "Create Admin User");
        }

        // 2. Role

        var role = await roleManager.FindByNameAsync(AdminRoleName);

        if (role is null)
        {
            role = RoleEntity.Create(
                AdminRoleName,
                "Access to all system");

            var roleResult = await roleManager.CreateAsync(role);

            EnsureSucceeded(roleResult, "Create SystemAdmin Role");
        }

        // 3. UserRole
        // Identity manages UserRoles through UserManager.

        if (!await userManager.IsInRoleAsync(user, AdminRoleName))
        {
            var assignResult = await userManager.AddToRoleAsync(
                user,
                AdminRoleName);

            EnsureSucceeded(assignResult, "Assign SystemAdmin Role");
        }

        // 4. Group

        GroupEntity? group = await context.Groups
            .FirstOrDefaultAsync(
                cancellationToken);

        if (group is null)
        {
            group = GroupEntity.Create(
                "SystemAdmin",
                "SystemAdmin",
                "SystemAdmin");

            context.Groups.Add(group);

            await context.SaveChangesAsync(cancellationToken);
        }

        // 5. UserRoleGroup
        //
        // Identity UserRole has a composite key:
        // UserId + RoleId
        //
        // Group membership must use these two identifiers.
        //
        // Add the UserRoleGroup through the appropriate
        // Domain method after confirming its exact signature.

        // 6. Privileges
        // 7. GroupPrivileges
        // 8. RolePrivileges
        // 9. UserPrivileges
        // 10. UserRolePrivileges
        // 11. Menus
        if (!await context.Menus.AnyAsync())
        {
            var data = InitialSeedMenuData.InitialMenus();
            await context.Set<MenuEntity>().AddRangeAsync(data);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedApplicationDataAsync(
        DatabaseContext context,
        CancellationToken cancellationToken)
    {
        // Application initial data.
    }

    private static void EnsureSucceeded(
        IdentityResult result,
        string operation)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join(
            Environment.NewLine,
            result.Errors.Select(error =>
                $"{error.Code}: {error.Description}"));

        throw new InvalidOperationException(
            $"{operation} failed:{Environment.NewLine}{errors}");
    }
}
