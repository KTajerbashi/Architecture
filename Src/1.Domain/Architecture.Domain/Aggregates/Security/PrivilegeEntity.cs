using Architecture.Domain.Aggregates.Setting;
using Architecture.SharedKernel.Enums;

namespace Architecture.Domain.Aggregates.Security;

[Table("Privileges", Schema = "Security")]
public class PrivilegeEntity : AggregateRoot<int>
{
    private PrivilegeEntity()
    {
    }
    public string Command { get; private set; }
    public string Title { get; private set; }
    public PrivilegeEnum Type { get; private set; }
    public int Order { get; private set; }

    // Parent relationship
    public int? ParentId { get; private set; }
    public virtual PrivilegeEntity Parent { get; private set; }

    // Read-only collections
    private readonly List<PrivilegeEntity> _children = new();
    public IReadOnlyCollection<PrivilegeEntity> Children => _children.AsReadOnly();

    private readonly List<MenuEntity> _menus = new();
    public IReadOnlyCollection<MenuEntity> Menus => _menus.AsReadOnly();

    private readonly List<GroupPrivilegeEntity> _groupPrivileges = new();
    public IReadOnlyCollection<GroupPrivilegeEntity> GroupPrivileges => _groupPrivileges.AsReadOnly();

    private readonly List<UserRolePrivilegeEntity> _userRolePrivileges = new();
    public IReadOnlyCollection<UserRolePrivilegeEntity> UserRolePrivileges => _userRolePrivileges.AsReadOnly();

    public static PrivilegeEntity Create(
        string command,
        string title,
        PrivilegeEnum type,
        int order = 0)
    {
        // Validate business rules
        if (string.IsNullOrWhiteSpace(command))
            throw new ArgumentException("Command cannot be empty", nameof(command));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        if (order < 0)
            throw new ArgumentException("Order must be non-negative", nameof(order));

        return new PrivilegeEntity
        {
            //ParentId = parentId,
            Command = command,
            Title = title,
            Type = type,
            Order = order
        };
    }
    public void UpdateDetails(string title, PrivilegeEnum? type = null, int? order = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));

        Title = title;

        if (type.HasValue)
            Type = type.Value;

        if (order.HasValue)
        {
            if (order.Value < 0)
                throw new ArgumentException("Order must be non-negative", nameof(order));

            //Order = order.Value;
        }

        // Add domain event if needed
        // AddDomainEvent(new PrivilegeDetailsUpdatedEvent(this));
    }


    public void AddChild(PrivilegeEntity child)
    {
        if (child == null)
            throw new DomainStateException(nameof(child));

        // Check if already exists
        if (_children.Any(c => c.Id == child.Id))
            throw new DomainStateException($"Child privilege with ID {child.Id} is already assigned");

        //// Prevent circular reference
        //if (child.IsCircularReference(this))
        //    throw new DomainInvalidEntityStateException("Cannot add child that would create a circular reference");

        _children.Add(child);
        //child.SetParent(this);

        // Add domain event if needed
        // AddDomainEvent(new ChildPrivilegeAddedEvent(this, child));
    }


    public void ToggleGroupPrivilege(int entityId, bool isGrant)
    {
        if (_groupPrivileges.Any(x => x.GroupId == entityId))
        {
            var record = _groupPrivileges.FirstOrDefault(x => x.GroupId == entityId);
            record.SetIsGrant(isGrant);
        }
        else
        {
            _groupPrivileges.Add(GroupPrivilegeEntity.CreateByPrivilegeAggregate(entityId, isGrant));
        }
    }

    public void ToggleUserRolePrivilege(int entityId, bool isGrant)
    {
        if (_userRolePrivileges.Any(x => x.UserRoleId == entityId))
        {
            var record = _userRolePrivileges.FirstOrDefault(x => x.UserRoleId == entityId);
            record.SetIsGrant(isGrant);
        }
        else
        {
            _userRolePrivileges.Add(UserRolePrivilegeEntity.CreateByPrivilegeAggregate(entityId, isGrant));
        }
    }

    public void SetParent(int parentId)
    {
        ParentId = parentId;
    }
}
