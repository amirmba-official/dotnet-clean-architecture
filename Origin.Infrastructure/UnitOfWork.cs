using System;
using System.Collections.Generic;
using System.Text;
using Origin.Domain.Interfaces;
using Origin.Infrastructure.Context;
using Origin.Infrastructure.Repository;

namespace Origin.Infrastructure;

public class UnitOfWork(AppPostgresDbContext context) : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    public IGenericRepository<TEntity> Repository<TEntity>()
        where TEntity : class
    {
        if (_repositories.ContainsKey(typeof(TEntity)))
            return (IGenericRepository<TEntity>)_repositories[typeof(TEntity)];

        var repository = new GenericRepository<TEntity>(context);
        _repositories.Add(typeof(TEntity), repository);

        return repository;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await context.SaveChangesAsync(cancellationToken);

    public void Dispose()
        => context.Dispose();
}
