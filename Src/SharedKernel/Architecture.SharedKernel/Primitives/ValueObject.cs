
namespace Architecture.SharedKernel.Primitives;

public class EntityId : ValueObject<EntityId>
{
    public Guid Value { get; private set; }
    public static EntityId FromString(string value) => new(value);
    public static EntityId FromGuid(Guid value) => new() { Value = value };
    public static EntityId Generate() => FromGuid(Guid.NewGuid());
    public EntityId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValueObjectStateException("ValidationErrorIsRequire", nameof(EntityId));
        }

        if (!Guid.TryParse(value, out var guid))
        {
            throw new ValueObjectStateException("ValidationErrorInvalidValue", nameof(EntityId));
        }
    }

    private EntityId() { }

    public override string ToString() => Value.ToString();

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public static explicit operator string(EntityId source) => source.Value.ToString();

    public static implicit operator EntityId(string value) => new(value);

    public static explicit operator Guid(EntityId source) => source.Value;

    public static implicit operator EntityId(Guid value) => FromGuid(value);
}

public abstract class ValueObject<TValueObject> : IEquatable<TValueObject>
    where TValueObject : ValueObject<TValueObject>
{
    public bool Equals(TValueObject other) => this == other!;

    public override bool Equals(object obj)
    {
        if (obj is TValueObject otherObject)
        {
            return GetEqualityComponents().SequenceEqual(otherObject.GetEqualityComponents());
        }
        return false;
    }

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Select(x => x != null ? x.GetHashCode() : 0)
            .Aggregate((x, y) => x ^ y);
    }

    protected abstract IEnumerable<object> GetEqualityComponents();
    public static bool operator ==(ValueObject<TValueObject> right, ValueObject<TValueObject> left)
    {
        if (right is null && left is null)
            return true;
        if (right is null || left is null)
            return false;
        return right.Equals(left);
    }
    public static bool operator !=(ValueObject<TValueObject> right, ValueObject<TValueObject> left) => !(right == left);
}
