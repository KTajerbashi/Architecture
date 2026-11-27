namespace Architecture.Domain.Aggregates.Security;

[Table("Organizations", Schema = "Security")]
public class OrganizationEntity : AggregateRoot<int>
{
    public Title Title { get; private set; }

    // Self Reference
    public int? ParentId { get; private set; }
    public OrganizationEntity Parent { get; private set; }
    private readonly List<OrganizationEntity> _children = new();
    public virtual IReadOnlyCollection<OrganizationEntity> Children => _children;
    // EF Constructor
    private OrganizationEntity() { }

    private OrganizationEntity(Title title, int? parentId)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        ParentId = parentId;
    }

    public static OrganizationEntity Create(Title title, int? parentId = null)
        => new(title, parentId);

    public void UpdateTitle(Title title)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
    }

    public void AddChild(OrganizationEntity child)
    {
        if (child == null)
            throw new ArgumentNullException(nameof(child));

        child.SetParent(this);
        _children.Add(child);
    }

    private void SetParent(OrganizationEntity parent)
    {
        Parent = parent;
    }

    public void Update(Title title)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
    }
}
