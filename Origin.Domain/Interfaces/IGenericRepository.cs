using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Origin.Domain.Interfaces;

public interface IGenericRepository<TEntity> where TEntity : class
{
    IQueryable<TEntity> Get();
    IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity?> GetByIdAsync(object id);
    Task<TEntity?> GetEntityByAsync(Expression<Func<TEntity, bool>> predicate);
    Task CreateAsync(TEntity entity);
    void Update(TEntity entity);
    Task UpdateAsync(object id);
    void Remove(TEntity entity);
    Task RemoveAsync(object id);
}