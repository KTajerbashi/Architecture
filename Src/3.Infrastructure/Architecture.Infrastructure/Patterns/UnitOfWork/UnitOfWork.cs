using Architecture.Application.Patterns.UnitOfWork;
using Architecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace Architecture.Infrastructure.Patterns.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork, IScopeLifetime
{
    private readonly DatabaseContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(DatabaseContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task BeginTransactionAsync(
        CancellationToken cancellation = default)
    {
        if (_transaction is not null)
        {
            throw new InvalidOperationException(
                "A transaction is already in progress.");
        }

        _transaction = await _context.Database.BeginTransactionAsync(cancellation);
    }

    public async Task CommitTransactionAsync(
        CancellationToken cancellation = default)
    {
        if (_transaction is null)
        {
            throw new InvalidOperationException(
                "There is no active transaction to commit.");
        }

        try
        {
            await _context.SaveChangesAsync(cancellation);

            await _transaction.CommitAsync(cancellation);
        }
        catch
        {
            await RollbackTransactionAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task RollbackTransactionAsync(
        CancellationToken cancellation = default)
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            await _transaction.RollbackAsync(cancellation);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellation = default)
    {
        return _context.SaveChangesAsync(cancellation);
    }

    public async Task TransactionAsync(
        Func<Task> func,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(func);

        await BeginTransactionAsync(cancellationToken);

        try
        {
            await func();

            await CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await RollbackTransactionAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<TResult> TransactionAsync<TResult>(
        Func<Task<TResult>> func,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(func);

        await BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await func();

            await CommitTransactionAsync(cancellationToken);

            return result;
        }
        catch
        {
            await RollbackTransactionAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task DisposeTransactionAsync()
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.DisposeAsync();

        _transaction = null;
    }
}
