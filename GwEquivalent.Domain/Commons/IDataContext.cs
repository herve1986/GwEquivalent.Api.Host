using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace GwEquivalent.Domain.Commons;

public interface IDataContext
{
    int SaveChanges();

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    IExecutionStrategy CreateExecutionStrategy();
    Task<IDbContextTransaction> BeginTransaction(CancellationToken cancellationToken = default);

    ChangeTracker GetChangeTracker();
}
