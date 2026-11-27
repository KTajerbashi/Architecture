using System.ComponentModel.DataAnnotations.Schema;
using Architecture.SharedKernel.Guards;

namespace Architecture.SharedKernel.Primitives;

public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    protected Entity(TId id)
    {
        Id = Guard.NotDefault(id);
    }

    // Required for ORM materialization only. Never call from domain code.
    protected Entity()
    {
        Id = default!;
    }
    public virtual void Delete()
    {
        IsDeleted = true;
        IsActive = false;
    }
    public virtual void Restore()
    {
        IsDeleted = false;
        IsActive = true;
    }
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public TId Id { get; protected set; }
    public EntityId EntityId { get; protected set; } = EntityId.Generate();
    public int CreatedByUserRoleId { get; protected set; }
    public DateTime CreatedDate { get; protected set; }

    public int? UpdatedByUserRoleId { get; protected set; }
    public DateTime? UpdatedDate { get; protected set; }

    public bool IsActive { get; protected set; }
    public bool IsDeleted { get; protected set; }

    public bool Equals(Entity<TId>? other)
    {
        if (other is null) { return false; }
        if (ReferenceEquals(this, other)) { return true; }
        if (GetType() != other.GetType()) { return false; }

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity<TId> other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
}
