namespace Architecture.Domain.Aggregates.Security;

[Table("RolePrivileges", Schema = "Security")]
public class RolePrivilegeEntity : Entity<int>
{
    public int RoleId { get; private set; }

    public long PrivilegeId { get; private set; }

    protected RolePrivilegeEntity() { }

    public RolePrivilegeEntity(
        long id,
        int roleId,
        long privilegeId)
    {
        RoleId = Guard.NotDefault(roleId);
        PrivilegeId = Guard.NotDefault(privilegeId);
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public void Delete() => IsDeleted = true;
}
