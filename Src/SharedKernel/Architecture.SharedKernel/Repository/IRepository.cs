using Architecture.SharedKernel.Primitives;

namespace Architecture.SharedKernel.Repository;

public interface IRepository<TAggregateRoot, in TId>
    where TAggregateRoot : AggregateRoot<TId>
    where TId : notnull
{
    Task<TAggregateRoot?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(TId id, CancellationToken cancellationToken = default);
    Task AddAsync(TAggregateRoot entity, CancellationToken cancellationToken = default);
    void Update(TAggregateRoot entity);
    void Delete(TAggregateRoot entity);
}

