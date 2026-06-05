using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Options;

namespace Origin.Domain.Interfaces;

public interface IMongoUnitOfWork
{
    IMongoGenericRepository<TEntity> Repository<TEntity>() where TEntity : class;
    string GetConnectionString();
    string GetDatabaseName();
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
