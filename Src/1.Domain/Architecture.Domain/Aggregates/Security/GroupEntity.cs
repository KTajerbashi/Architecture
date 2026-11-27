namespace Architecture.Domain.Aggregates.Security;

[Table("Groups", Schema = "Security")]
public class GroupEntity : AggregateRoot<int>
{
    private readonly List<GroupPrivilegeEntity> _groupPrivileges = new();
    private readonly List<UserRoleGroupEntity> _userRoleGroups = new();

    private GroupEntity()
    {

    }

    public Title Title { get; private set; } = Title.FromString(string.Empty);
    public Description Description { get; private set; } = Description.FromString(string.Empty);
    public string Key { get; private set; } = string.Empty;

    // Read-only collections for relationships
    public IReadOnlyCollection<GroupPrivilegeEntity> GroupPrivileges => _groupPrivileges.AsReadOnly();
    public IReadOnlyCollection<UserRoleGroupEntity> UserRoleGroups => _userRoleGroups.AsReadOnly();

    public static GroupEntity Create(Title title, Description description, string key)
    {
        // Validate business rules
        if (title == null)
            throw new DomainStateException(nameof(title));

        if (description == null)
            throw new DomainStateException(nameof(description));

        if (string.IsNullOrWhiteSpace(key))
            throw new DomainStateException("Key cannot be empty", nameof(key));

        return new GroupEntity
        {
            Title = title,
            Description = description,
            Key = key
        };
    }

    public void UpdateDetails(Title title, Description description)
    {
        // Validate business rules
        if (title == null)
            throw new DomainStateException(nameof(title));

        if (description == null)
            throw new DomainStateException(nameof(description));

        Title = title;
        Description = description;

        // Add domain event if needed
        // AddDomainEvent(new GroupDetailsUpdatedEvent(this));
    }

    public void AddUserRoleGroup(UserRoleGroupEntity userRoleGroup)
    {
        if (userRoleGroup == null)
            throw new DomainStateException(nameof(userRoleGroup));

        // Check if already exists
        var existRecord = _userRoleGroups.Find(urg => urg.UserRoleId == userRoleGroup.UserRoleId);
        if (existRecord is null)
            _userRoleGroups.Add(userRoleGroup);
        else
            existRecord.Restore();

        // Add domain event if needed
        // AddDomainEvent(new UserRoleAddedToGroupEvent(this, userRoleGroup));
    }

    public void RemoveUserRoleGroup(int userRoleId)
    {
        var userRoleGroup = UserRoleGroups.Single(x => x.UserRoleId == userRoleId);
        userRoleGroup.Delete();

        // Add domain event if needed
        // AddDomainEvent(new UserRoleRemovedFromGroupEvent(this, userRoleGroup));
    }

    public void AddGroupPrivilege(GroupPrivilegeEntity privilege)
    {
        if (privilege == null)
            throw new ArgumentNullException(nameof(privilege));

        // Check if already exists
        if (_groupPrivileges.Any(gp => gp.PrivilegeId == privilege.PrivilegeId))
            throw new InvalidOperationException($"Privilege {privilege.PrivilegeId} is already assigned to this group");

        _groupPrivileges.Add(privilege);

        // Add domain event if needed
        // AddDomainEvent(new PrivilegeAddedToGroupEvent(this, privilege));
    }

    public void RemoveGroupPrivilege(GroupPrivilegeEntity privilege)
    {
        if (privilege == null)
            throw new ArgumentNullException(nameof(privilege));

        if (!_groupPrivileges.Remove(privilege))
            throw new InvalidOperationException("Group privilege not found");

        // Add domain event if needed
        // AddDomainEvent(new PrivilegeRemovedFromGroupEvent(this, privilege));
    }

    public bool HasPrivilege(int privilegeId)
    {
        return _groupPrivileges.Any(gp => gp.Privilege?.Id == privilegeId);
    }

    public bool HasUserRole(int userRoleId)
    {
        return _userRoleGroups.Any(urg => urg.UserRoleId == userRoleId);
    }

    public void AddUserRole(int userRoleId)
    {
        bool alreadyExists = _userRoleGroups.Any(x => x.UserRoleId == userRoleId);

        if (alreadyExists)
            throw new InvalidOperationException(
                "User role already belongs to this group.");

        _userRoleGroups.Add(UserRoleGroupEntity.AddUserRole(userRoleId));
    }

}
