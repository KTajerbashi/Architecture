using Architecture.Domain.Aggregates.Security;
using Architecture.SharedKernel.Primitives;

namespace Architecture.Infrastructure.Identity.Entities;

[Table("UserRoles", Schema = "Security")]
public class UserRoleEntity : IdentityUserRole<int>
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; private set; }

    public EntityId EntityId { get; private set; } = EntityId.Generate();
    public int CreatedByUserRoleId { get; private set; }
    public DateTime CreatedDate { get; private set; }

    public int? UpdatedByUserRoleId { get; private set; }
    public DateTime? UpdatedDate { get; private set; }

    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }


    public virtual UserEntity User { get; private set; } = null!;
    public virtual RoleEntity Role { get; private set; } = null!;




    public bool IsCurrent { get; private set; }
    public void SetCurrent(bool value) => IsCurrent = value;

    public UserRoleEntity() { }

    public static UserRoleEntity Create(RoleEntity role)
    {
        return new()
        {
            Role = role
        };
    }

    public static UserRoleEntity Create(UserEntity entity)
    {
        return new()
        {
            User = entity
        };
    }
    private readonly List<UserRoleGroupEntity> _userRoleGroups = new();
    public virtual IReadOnlyCollection<UserRoleGroupEntity> UserRoleGroups => _userRoleGroups.AsReadOnly();

    private readonly List<UserRolePrivilegeEntity> _userRolePrivileges = new();
    public virtual IReadOnlyCollection<UserRolePrivilegeEntity> UserRolePrivileges => _userRolePrivileges.AsReadOnly();

}

