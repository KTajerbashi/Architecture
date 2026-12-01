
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
