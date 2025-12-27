using Microsoft.EntityFrameworkCore;

namespace Repository.Abstracts;

public interface IUnitOfWork<TContext> : IDisposable, IAsyncDisposable
    where TContext : DbContext
{
    TContext Context { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}