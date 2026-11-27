using Architecture.Domain.Aggregates.Setting;
using Architecture.Infrastructure.Identity.Entities;
using Architecture.Infrastructure.Persistence.Configuration;

namespace Architecture.Infrastructure.Persistence;

public abstract class BaseDatabaseContext : IdentityDbContext<
    UserEntity,          // TUser
    RoleEntity,          // TRole
    int,                // TKey
    UserClaimEntity,     // TUserClaim (default if not customized)
    UserRoleEntity,      // TUserRole (your custom one)
    UserLoginEntity,     // TUserLogin
    RoleClaimEntity,     // TRoleClaim
    UserTokenEntity      // TUserToken
    >
{
    protected BaseDatabaseContext()
    {
    }

    protected BaseDatabaseContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        ConfigureIdentity(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);

        builder.ConfigureShadowProperties();
    }



    private void ConfigureIdentity(ModelBuilder builder)
    {
        builder.Entity<MenuEntity>()
                .HasOne(m => m.Parent)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentId)
                .OnDelete(DeleteBehavior.Restrict);  // or DeleteBehavior.NoAction

        builder.Entity<UserEntity>().ToTable("Users", "Security");
        builder.Entity<RoleEntity>().ToTable("Roles", "Security");
        builder.Entity<UserRoleEntity>().ToTable("UserRoles", "Security");
        builder.Entity<UserClaimEntity>().ToTable("UserClaims", "Security");
        builder.Entity<RoleClaimEntity>().ToTable("RoleClaims", "Security");
        builder.Entity<UserTokenEntity>().ToTable("UserTokens", "Security");
        builder.Entity<UserLoginEntity>().ToTable("UserLogins", "Security");

        builder.Entity<SettingEntity>().ToTable("Settings", "Setting");
        builder.Entity<MenuEntity>().ToTable("Menus", "Setting");
    }


    public virtual DbSet<SettingEntity> Settings => Set<SettingEntity>();
    public virtual DbSet<MenuEntity> Menus => Set<MenuEntity>();


    public virtual DbSet<UserEntity> Users => Set<UserEntity>();
    public virtual DbSet<RoleEntity> Roles => Set<RoleEntity>();
    public virtual DbSet<UserRoleEntity> UserRoles => Set<UserRoleEntity>();
    public virtual DbSet<UserTokenEntity> UserTokens => Set<UserTokenEntity>();
    public virtual DbSet<UserClaimEntity> UserClaims => Set<UserClaimEntity>();
    public virtual DbSet<UserLoginEntity> UserLogins => Set<UserLoginEntity>();
    public virtual DbSet<RoleClaimEntity> RoleClaims => Set<RoleClaimEntity>();

}
