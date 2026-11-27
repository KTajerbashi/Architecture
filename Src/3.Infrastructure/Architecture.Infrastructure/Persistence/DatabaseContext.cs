using Architecture.Domain.Aggregates.Security;
using Architecture.Infrastructure.ValueConversion;

namespace Architecture.Infrastructure.Persistence;

public class DatabaseContext : BaseDatabaseContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
        configurationBuilder.AddConversionConfiguration();
    }
    public DbSet<GroupEntity> Groups => Set<GroupEntity>();
    public DbSet<GroupPrivilegeEntity> GroupPrivileges => Set<GroupPrivilegeEntity>();

    /// <summary>
    /// Aggregate
    /// </summary>
    public DbSet<PrivilegeEntity> Privileges => Set<PrivilegeEntity>();
    public DbSet<RolePrivilegeEntity> RolePrivileges => Set<RolePrivilegeEntity>();
    public DbSet<UserRoleGroupEntity> UserRoleGroups => Set<UserRoleGroupEntity>();
    public DbSet<UserPrivilegeEntity> UserPrivileges => Set<UserPrivilegeEntity>();
    public DbSet<UserRolePrivilegeEntity> UserRolePrivileges => Set<UserRolePrivilegeEntity>();

    public DbSet<OrganizationEntity> Organizations => Set<OrganizationEntity>();


}
