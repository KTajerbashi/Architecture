
using Architecture.Domain.Aggregates.Security;
using Architecture.SharedKernel.Enums;

namespace Architecture.Domain.Aggregates.Setting;

[Table("Menu", Schema = "Setting")]
public class MenuEntity : AggregateRoot<int>
{
    private readonly List<MenuEntity> _children = new();

    private MenuEntity()
    {
    }

    private MenuEntity(
        Title title,
        string titleEn,
        string? icon,
        string? path,
        int orderNo,
        MenuLevelEnum menuType,
        byte level)
    {
        SetTitle(title);
        SetTitleEn(titleEn);
        SetIcon(icon);
        SetPath(path);

        OrderNo = orderNo;
        MenuType = menuType;
        Level = level;
        Active = true;
    }

    #region Properties

    public Title Title { get; private set; } = null!;

    public string TitleEn { get; private set; } = string.Empty;

    public string? Icon { get; private set; }

    public string? Path { get; private set; }

    public byte Level { get; private set; }

    public int OrderNo { get; private set; }

    public MenuLevelEnum MenuType { get; private set; }

    public bool Active { get; private set; }

    #endregion

    #region Parent / Children

    public int? ParentId { get; private set; }

    public virtual MenuEntity? Parent { get; private set; }

    public virtual IReadOnlyCollection<MenuEntity> Children =>
        _children.AsReadOnly();

    #endregion

    #region Privilege

    public int? PrivilegeId { get; private set; }

    public virtual PrivilegeEntity? Privilege { get; private set; }

    #endregion

    #region Factory

    public static MenuEntity Create(MenuParameter.Create parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        if (parameter.ParentId.HasValue)
            throw new DomainStateException(
                "A root menu cannot have a parent.");

        Validate(
            parameter.Title,
            parameter.TitleEn,
            parameter.Path,
            parameter.OrderNo,
            parameter.MenuType,
            level: 1
            );

        return new MenuEntity(
            title: parameter.Title,
            titleEn: parameter.TitleEn,
            icon: parameter.Icon,
            path: parameter.Path,
            orderNo: parameter.OrderNo,
            menuType: parameter.MenuType,
            level: 1);
    }

    #endregion

    #region Child Management

    public MenuEntity AddChild(MenuParameter.Create parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        if (parameter.ParentId.HasValue)
            throw new DomainStateException(
                "ParentId must not be provided when adding a child.");

        var childLevel = (byte)(Level + 1);

        Validate(
            parameter.Title,
            parameter.TitleEn,
            parameter.Path,
            parameter.OrderNo,
            parameter.MenuType,
            childLevel);

        EnsureOrderIsUnique(parameter.OrderNo);

        var child = new MenuEntity(
            title: parameter.Title,
            titleEn: parameter.TitleEn,
            icon: parameter.Icon,
            path: parameter.Path,
            orderNo: parameter.OrderNo,
            menuType: parameter.MenuType,
            level: childLevel);

        child.Parent = this;
        child.ParentId = Id > 0 ? Id : null;

        _children.Add(child);

        return child;
    }

    public void RemoveChild(MenuEntity child)
    {
        ArgumentNullException.ThrowIfNull(child);

        if (!_children.Contains(child))
            return;

        // Only Aggregate and Link can be root menus.
        Validate(
            child.Title,
            child.TitleEn,
            child.Path,
            child.OrderNo,
            child.MenuType,
            level: 1
            );

        _children.Remove(child);

        child.Parent = null;
        child.ParentId = null;

        child.UpdateLevels(1);
    }

    #endregion

    #region Update

    public void Update(MenuParameter.Create parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        // Parent changes are handled separately through ChangeParent.
        var newLevel = Parent is null
            ? (byte)1
            : (byte)(Parent.Level + 1);

        Validate(
            parameter.Title,
            parameter.TitleEn,
            parameter.Path,
            parameter.OrderNo,
            parameter.MenuType,
            newLevel
            );

        ValidateChildren(
            parameter.MenuType,
            newLevel);

        if (Parent is not null)
        {
            EnsureOrderIsUnique(parameter.OrderNo, this);
        }

        SetTitle(parameter.Title);
        SetTitleEn(parameter.TitleEn);
        SetIcon(parameter.Icon);
        SetPath(parameter.Path);

        MenuType = parameter.MenuType;
        OrderNo = parameter.OrderNo;

        UpdateLevels(newLevel);
    }

    #endregion

    #region Parent Management

    public void ChangeParent(MenuEntity? newParent)
    {
        if (ReferenceEquals(Parent, newParent))
            return;

        // Prevent circular references.
        var current = newParent;

        while (current is not null)
        {
            if (ReferenceEquals(current, this))
                throw new DomainStateException(
                    "A menu cannot be its own ancestor.");

            current = current.Parent;
        }

        var newLevel = newParent is null
            ? (byte)1
            : (byte)(newParent.Level + 1);

        if (newParent is not null)
        {
            newParent.EnsureOrderIsUnique(OrderNo, this);
        }

        // Validate this menu and all its descendants
        // before changing the relationship.
        ValidateSubtree(
            this,
            newLevel,
            newParent?.MenuType);

        Parent?._children.Remove(this);

        Parent = newParent;
        ParentId = newParent is { Id: > 0 }
            ? newParent.Id
            : null;

        newParent?._children.Add(this);

        UpdateLevels(newLevel);
    }

    #endregion

    #region State

    public void Activate()
    {
        Active = true;
    }

    public void Deactivate()
    {
        Active = false;
    }

    #endregion

    #region Ordering

    public void ChangeOrder(int orderNo)
    {
        ValidateOrder(orderNo);

        if (Parent is not null)
            EnsureOrderIsUnique(orderNo, this);

        OrderNo = orderNo;
    }

    private void EnsureOrderIsUnique(
        int orderNo,
        MenuEntity? except = null)
    {
        if (_children.Any(x =>
                !ReferenceEquals(x, except) &&
                x.OrderNo == orderNo))
        {
            throw new DomainStateException(
                "Another menu already has this order number.");
        }
    }

    private static void ValidateOrder(int orderNo)
    {
        if (orderNo <= 0)
            throw new DomainStateException(
                "Order number must be greater than zero.");
    }

    #endregion

    #region Validation

    private static void Validate(
        Title title,
        string titleEn,
        string? path,
        int orderNo,
        MenuLevelEnum menuType,
        byte level
        )
    {
        if (title is null)
            throw new DomainStateException(
                "Menu title is required.");

        if (string.IsNullOrWhiteSpace(titleEn))
            throw new DomainStateException(
                "Menu English title is required.");

        ValidateOrder(orderNo);

        if (!Enum.IsDefined(typeof(MenuLevelEnum), menuType))
            throw new DomainStateException(
                "Invalid menu type.");

        if (level is < 1 or > 3)
            throw new DomainStateException(
                "Menu hierarchy cannot exceed three levels.");

        // Path rules
        if (menuType == MenuLevelEnum.Link)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new DomainStateException(
                    "Path is required for Link menus.");
        }
        else if (!string.IsNullOrWhiteSpace(path))
        {
            throw new DomainStateException(
                "Aggregate and Sub menus cannot have a path.");
        }
    }

    private void ValidateChildren(
        MenuLevelEnum newType,
        byte newLevel)
    {
        foreach (var child in _children)
        {
            ValidateSubtree(
                child,
                (byte)(newLevel + 1),
                newType);
        }
    }

    private static void ValidateSubtree(
        MenuEntity menu,
        byte level,
        MenuLevelEnum? parentType)
    {
        Validate(
            menu.Title,
            menu.TitleEn,
            menu.Path,
            menu.OrderNo,
            menu.MenuType,
            level);

        foreach (var child in menu._children)
        {
            ValidateSubtree(
                child,
                (byte)(level + 1),
                menu.MenuType);
        }
    }

    #endregion

    #region Level Management

    private void UpdateLevels(byte level)
    {
        Level = level;

        foreach (var child in _children)
        {
            child.UpdateLevels((byte)(level + 1));
            child.ParentId = Id > 0 ? Id : null;
        }
    }

    #endregion

    #region Private Setters

    private void SetTitle(Title title)
    {
        if (title is null)
            throw new DomainStateException(
                "Menu title is required.");

        Title = title;
    }

    private void SetTitleEn(string titleEn)
    {
        if (string.IsNullOrWhiteSpace(titleEn))
            throw new DomainStateException(
                "Menu English title is required.");

        TitleEn = titleEn.Trim();
    }

    private void SetIcon(string? icon)
    {
        Icon = string.IsNullOrWhiteSpace(icon)
            ? null
            : icon.Trim();
    }

    private void SetPath(string? path)
    {
        Path = string.IsNullOrWhiteSpace(path)
            ? null
            : path.Trim();
    }

    #endregion
}
