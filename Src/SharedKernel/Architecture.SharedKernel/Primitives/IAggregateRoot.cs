using Architecture.SharedKernel.Guards;
using Architecture.SharedKernel.MediatR;

namespace Architecture.SharedKernel.Primitives;

public interface IAggregateRoot
{
    IReadOnlyCollection<IEventDomain> DomainEvents { get; }

    void ClearDomainEvents();
}

public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
    where TId : notnull
{
    private readonly List<IEventDomain> _domainEvents = [];

    protected AggregateRoot(TId id) : base(id)
    {
    }

    // Required for ORM materialization only.
    protected AggregateRoot()
    {
    }

    public IReadOnlyCollection<IEventDomain> DomainEvents => _domainEvents.AsReadOnly();

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void RaiseDomainEvent(IEventDomain domainEvent)
    {
        Guard.NotNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }
}
