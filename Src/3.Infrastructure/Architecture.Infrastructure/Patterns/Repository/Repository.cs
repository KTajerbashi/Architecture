using Architecture.Application.Patterns.Repository;
using Architecture.Infrastructure.Persistence;
using Architecture.SharedKernel.Primitives;

namespace Architecture.Infrastructure.Patterns.Repository;

public abstract class Repository<TAggregateRoot, TId> : IRepository<TAggregateRoot, TId>, IScopeLifetime
    where TAggregateRoot : AggregateRoot<TId>
    where TId : notnull
{
    protected readonly DatabaseContext Context;
    protected readonly DbSet<TAggregateRoot> DbSet;
    public Repository(DatabaseContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
        DbSet = Context.Set<TAggregateRoot>();
    }
    public virtual async Task<TAggregateRoot?> GetByIdAsync(
      TId id,
      CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(id);

        return await DbSet.FindAsync(
            new object?[] { id },
            cancellationToken);
    }

    public virtual async Task<bool> ExistsAsync(
        TId id,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(id);

        var entity = await DbSet.FindAsync(
            new object?[] { id },
            cancellationToken);

        return entity is not null;
    }

    public virtual async Task AddAsync(
        TAggregateRoot entity,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await DbSet.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(TAggregateRoot entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var entry = Context.Entry(entity);

        if (entry.State == EntityState.Detached)
        {
            DbSet.Attach(entity);
        }

        Context.Entry(entity).State = EntityState.Modified;
    }

    public virtual void Delete(TAggregateRoot entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DbSet.Remove(entity);
    }

}
