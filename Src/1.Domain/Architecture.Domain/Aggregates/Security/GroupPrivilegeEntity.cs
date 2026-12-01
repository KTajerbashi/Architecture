namespace Architecture.Domain.Aggregates.Security;

[Table("GroupPrivileges", Schema = "Security")]
public class GroupPrivilegeEntity : Entity<int>
{
    public bool IsGrant { get; private set; }

    // Relationships
    [ForeignKey(nameof(Group))]
    public int GroupId { get; private set; }
    public virtual GroupEntity Group { get; private set; } 

    [ForeignKey(nameof(Privilege))]
    public int PrivilegeId { get; private set; }
    public virtual PrivilegeEntity Privilege { get; private set; }

    public static GroupPrivilegeEntity CreateByGroupAggregate(int privilegeId, bool isGrant)
    {
        return new()
        {
            PrivilegeId = privilegeId,
            IsGrant = isGrant
        };
    }
    public static GroupPrivilegeEntity CreateByPrivilegeAggregate(int groupId, bool isGrant)
    {
        return new()
        {
            GroupId = groupId,
            IsGrant = isGrant
        };
    }

    public void SetIsGrant(bool isGrant)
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
    #endregion
}
