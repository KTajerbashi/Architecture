namespace Architecture.Application.Patterns.UnitOfWork;

public interface IUnitOfWork
{
    Task TransactionAsync(Func<Task> func, CancellationToken cancellationToken = default);
    Task<TResult> TransactionAsync<TResult>(Func<Task<TResult>> func, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellation = default);
    Task BeginTransactionAsync(CancellationToken cancellation = default);
    Task CommitTransactionAsync(CancellationToken cancellation = default);
    Task RollbackTransactionAsync(CancellationToken cancellation = default);
}
