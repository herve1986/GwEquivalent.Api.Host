using GwEquivalent.Domain.Commons;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using System.Reflection;

namespace GwEquivalent.Infrastructure.Persistences;

public sealed class Context(DbContextOptions<Context> options) : DbContext(options), IDataContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public IExecutionStrategy CreateExecutionStrategy()
        => Database.CreateExecutionStrategy();

    public Task<IDbContextTransaction> BeginTransaction(CancellationToken cancellationToken = default)
        => Database.BeginTransactionAsync(cancellationToken);

    public ChangeTracker GetChangeTracker()
        => ChangeTracker;
}
