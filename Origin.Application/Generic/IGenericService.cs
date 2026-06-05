using System;
using System.Linq.Expressions;

namespace Origin.Application.Generic;

public interface IGenericService<TEntity> where TEntity : class
{
    IQueryable<TEntity> Get();
    IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity?> GetByIdAsync(object id);
    Task<TEntity?> GetEntityByAsync(Expression<Func<TEntity, bool>> predicate);
    Task CreateAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task UpdateAsync(object id);
    Task RemoveAsync(TEntity entity);
    Task RemoveAsync(object id);
}
