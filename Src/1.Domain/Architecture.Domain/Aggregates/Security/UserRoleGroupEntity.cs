namespace Architecture.Domain.Aggregates.Security;

[Table("UserRoleGroups", Schema = "Security")]
public class UserRoleGroupEntity : Entity<int>
{
    private UserRoleGroupEntity()
    {

    }

    // Relationships
    [ForeignKey(nameof(Group))]
    public int GroupId { get; private set; }
    public virtual GroupEntity Group { get; private set; }


    //[ForeignKey(nameof(UserRole))]
    public int UserRoleId { get; private set; }
    //public virtual UserRoleEntity UserRole { get; private set; }

    public static UserRoleGroupEntity AddUserRole(int userRoleId)
    {
        return new UserRoleGroupEntity()
        {
            UserRoleId = userRoleId,
        };
    }

    #region Properties
    #endregion
    #region Constructor
    #endregion
    #region Methods
    #endregion
    #region Relations
    #endregion

}
