using Architecture.SharedKernel.Primitives;

namespace Architecture.Infrastructure.Identity.Entities;

[Table("Users", Schema = "Security")]
public class UserEntity : IdentityUser<int>
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string? DisplayName { get; private set; }
    public string? NationalCode { get; private set; }


    public EntityId EntityId { get; private set; } = EntityId.Generate();
    public int CreatedByUserRoleId { get; private set; }
    public DateTime CreatedDate { get; private set; }

    public int? UpdatedByUserRoleId { get; private set; }
    public DateTime? UpdatedDate { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }

    public UserEntity()
    {

    }

    public static UserEntity Create(
        string firstName,
        string lastName,
        string nationalCode,
        string userName,
        string email,
        string phoneNumber
        )
    {
        return new()
        {
            FirstName = firstName,
            LastName = lastName,
            NationalCode = nationalCode,
            UserName = userName,
            Email = email,
            PhoneNumber = phoneNumber,
            DisplayName = $"{firstName} {lastName}",
        };
    }

    internal UserRoleEntity AddUserRole(RoleEntity roleAgg)
    {
        var record = UserRoleEntity.Create(roleAgg);
        _userRoles.Add(record);
        return record;
    }

    private readonly List<UserRoleEntity> _userRoles = new();
    public virtual IReadOnlyCollection<UserRoleEntity> UserRoles => _userRoles.AsReadOnly();
}
