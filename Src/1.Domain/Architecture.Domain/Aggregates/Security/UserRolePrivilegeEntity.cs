namespace Architecture.Domain.Aggregates.Security;

[Table("UserRolePrivileges", Schema = "Security")]
public class UserRolePrivilegeEntity : Entity<int>
{
    public bool IsGrant { get; private set; }

    // Relationships
    [ForeignKey(nameof(Privilege))]
    public int PrivilegeId { get; private set; }
    public virtual PrivilegeEntity Privilege { get; private set; }

    //[ForeignKey(nameof(UserRole))]
    public int UserRoleId { get; private set; }
    //public virtual UserRoleEntity UserRole { get; private set; }

    public static UserRolePrivilegeEntity CreateByPrivilegeAggregate(int userRoleId, bool isGrant)
    {
        return new()
        {
            UserRoleId = userRoleId,
            IsGrant = isGrant
        };
    }

    internal void SetIsGrant(bool isGrant)
    {
        IsGrant = isGrant;
    }

    #region Properties
    #endregion
    #region Constructor
    #endregion
    #region Methods
    #endregion
    #region Relations
    private readonly List<UserRolePrivilegeEntity> _userRolePrivileges = new();
    public IReadOnlyCollection<UserRolePrivilegeEntity> UserRolePrivileges => _userRolePrivileges.AsReadOnly();
    #endregion
}
