namespace Architecture.Domain.Aggregates.Security;

[Table("UserPrivileges", Schema = "Security")]
public class UserPrivilegeEntity : Entity<int>
{
    public int UserId { get; private set; }

    public int PrivilegeId { get; private set; }

    protected UserPrivilegeEntity() { }

    public UserPrivilegeEntity(
        int userId,
        int privilegeId)
    {
        UserId = Guard.NotDefault(userId);
        PrivilegeId = Guard.NotDefault(privilegeId);
    }

}
