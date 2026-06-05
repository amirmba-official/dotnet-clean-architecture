using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Options;
using Origin.Domain.Interfaces;
using Origin.Infrastructure.Context;
using Origin.Infrastructure.Repository;

namespace Origin.Infrastructure;

public class MongoUnitOfWork(IOptions<AppMongoDbSettings> options) : IMongoUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    public IMongoGenericRepository<TEntity> Repository<TEntity>()
        where TEntity : class
    {
        if (_repositories.ContainsKey(typeof(TEntity)))
            return (IMongoGenericRepository<TEntity>)_repositories[typeof(TEntity)];

        var repository = new MongoGenericRepository<TEntity>(options);
        _repositories.Add(typeof(TEntity), repository);

        return repository;
    }

    public string GetConnectionString() => options.Value.ConnectionString;

    public string GetDatabaseName() => options.Value.DatabaseName;

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default) => Task.FromResult(0);
}
