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
        string icon,
        string path,
        int orderNo,
        MenuLevelEnum menuType)
    {
        SetTitle(title);
        SetTitleEn(titleEn);
        SetIcon(icon);
        SetMenuType(menuType);
        SetPath(path);

        OrderNo = orderNo;
        Level = 0;
        Active = true;
    }

    #region Properties

    public Title Title { get; private set; }

    public string TitleEn { get; private set; }

    public string Icon { get; private set; }

    public string Path { get; private set; }

    public byte Level { get; private set; }

    public int OrderNo { get; private set; }

    public MenuLevelEnum MenuType { get; private set; }

    public bool Active { get; private set; }

    #endregion

    #region Parent

    public int? ParentId { get; private set; }

    public virtual MenuEntity Parent { get; private set; }

    public virtual IReadOnlyCollection<MenuEntity> Children
        => _children.AsReadOnly();

    #endregion

    #region Privilege

    public int? PrivilegeId { get; private set; }

    public virtual PrivilegeEntity Privilege { get; private set; }

    #endregion

    #region Factory

    public static MenuEntity Create(MenuParameter.Create parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        Validate(parameter);

        return new MenuEntity(
            title: parameter.Title,
            titleEn: parameter.TitleEn,
            icon: parameter.Icon,
            path: parameter.Path,
            orderNo: parameter.OrderNo,
            menuType: parameter.MenuType
            );
    }

    #endregion

    #region Child

    public MenuEntity AddChild(MenuParameter.Create parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);
        Validate(parameter.Title, parameter.TitleEn, parameter.Path, parameter.MenuType);

        var child = new MenuEntity(
            title: parameter.Title,
            titleEn: parameter.TitleEn,
            icon: parameter.Icon,
            path: parameter.Path,
            orderNo: parameter.OrderNo,
            menuType: parameter.MenuType
            );

        _children.Add(child);

        return child;
    }

    public void RemoveChild(MenuEntity child)
    {
        ArgumentNullException.ThrowIfNull(child);

        if (!_children.Remove(child))
            return;

        child.ParentId = null;
        child.Parent = null;
    }

    #endregion

    #region Update

    public void Update(MenuParameter.Create parameter)
    {
        ArgumentNullException.ThrowIfNull(parameter);

        Validate(
            parameter.Title,
            parameter.TitleEn,
            parameter.Path,
            parameter.MenuType);

        SetTitle(parameter.Title);
        SetTitleEn(parameter.TitleEn);
        SetIcon(parameter.Icon);
        SetMenuType(parameter.MenuType);
        SetPath(parameter.Path);

        OrderNo = parameter.OrderNo;

        ChangeParent(parameter.ParentId);
    }

    #endregion

    #region Parent Management

    public void ChangeParent(int? parentId)
    {
        if (parentId == Id)
            throw new DomainStateException("A menu cannot be its own parent.");

        if (ParentId == parentId)
            return;

        ParentId = parentId;
    }

    #endregion

    #region State

    public void Activate() => Active = true;

    public void Deactivate() => Active = false;

    #endregion

    #region Ordering

    public void ChangeOrder(int orderNo)
    {
        if (orderNo <= 0)
            throw new DomainStateException("Order number must be greater than zero.");

        OrderNo = orderNo;
    }

    #endregion

    #region Private Methods

    private static void Validate(MenuParameter.Create parameter)
    {
        Validate(
            parameter.Title,
            parameter.TitleEn,
            parameter.Path,
            parameter.MenuType);
    }

    private static void Validate(
        Title title,
        string titleEn,
        string path,
        MenuLevelEnum menuType)
    {
        if (title is null)
            throw new DomainStateException("Menu title is required.");

        if (string.IsNullOrWhiteSpace(titleEn))
            throw new DomainStateException("Menu English title is required.");

        if (menuType == MenuLevelEnum.Link && string.IsNullOrWhiteSpace(path))
            throw new DomainStateException("Path is required for Link menu.");

        if (menuType != MenuLevelEnum.Link && !string.IsNullOrWhiteSpace(path))
            throw new DomainStateException("Parent/Sub menu cannot have a path.");
    }

    private void SetTitle(Title title)
    {
        if (title is null)
            throw new DomainStateException("Menu title is required.");

        Title = title;
    }

    private void SetTitleEn(string titleEn)
    {
        if (string.IsNullOrWhiteSpace(titleEn))
            throw new DomainStateException("Menu English title is required.");

        TitleEn = titleEn.Trim();
    }

    private void SetIcon(string icon)
    {
        Icon = string.IsNullOrWhiteSpace(icon)
            ? null
            : icon.Trim();
    }

    private void SetPath(string path)
    {
        Path = string.IsNullOrWhiteSpace(path)
            ? null
            : path.Trim();
    }

    private void SetMenuType(MenuLevelEnum menuType)
    {
        MenuType = menuType;
    }

    #endregion
}
