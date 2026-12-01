using Architecture.SharedKernel.Primitives;

namespace Architecture.Infrastructure.Identity.Entities;

[Table("Roles", Schema = "Security")]
public class RoleEntity : IdentityRole<int>
{
    public Title Title { get; set; }
    public Description Description { get; set; }

    private readonly List<UserRoleEntity> _userRoles = new();
    public virtual IReadOnlyCollection<UserRoleEntity> UserRoles => _userRoles.AsReadOnly();
    public EntityId EntityId { get; private set; } = EntityId.Generate();
    public int CreatedByUserRoleId { get; private set; }
    public DateTime CreatedDate { get; private set; }

    public int? UpdatedByUserRoleId { get; private set; }
    public DateTime? UpdatedDate { get; private set; }

    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }

    public RoleEntity() { }

    public static RoleEntity Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Role name is required.", nameof(name));
        return new RoleEntity
        {
            Name = name,              // <-- required by Identity
            NormalizedName = name.ToUpperInvariant(), // optional, Identity normalizes on Create
            Description = description,
            Title = name.ToUpperInvariant(),
        };
    }
}
