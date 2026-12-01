using Architecture.Infrastructure.Identity.Entities;

namespace Architecture.Infrastructure.Configrations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRoleEntity>
{
    public void Configure(EntityTypeBuilder<UserRoleEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(ur => ur.IsActive).IsRequired();
        builder.HasKey(ur => new { ur.UserId, ur.RoleId });
        builder.HasOne(x => x.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(x => x.UserId)
            .IsRequired();

        builder.HasOne(x => x.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(x => x.RoleId)
            .IsRequired();

        builder.ToTable("UserRoles", "Security");
    }
}
