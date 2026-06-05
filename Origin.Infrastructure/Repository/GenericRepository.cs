using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Origin.Domain.Interfaces;
using Origin.Infrastructure.Context;

namespace Origin.Infrastructure.Repository;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    private readonly AppPostgresDbContext _context;
    private readonly DbSet<TEntity> _entities;
    public GenericRepository(AppPostgresDbContext context)
    {
        _context = context;
        _entities = _context.Set<TEntity>();
    }

    public async Task CreateAsync(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        await _entities.AddAsync(entity);
    }

    public IQueryable<TEntity> Get() => _entities.AsQueryable();

    public IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> predicate) => _entities.Where(predicate).AsQueryable();

    public async Task<TEntity?> GetByIdAsync(object id) => await _entities.FindAsync(id);

    public async Task<TEntity?> GetEntityByAsync(Expression<Func<TEntity, bool>> predicate) => await _entities.FirstOrDefaultAsync(predicate);

    public void Remove(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _entities.Remove(entity);
    }

    public async Task RemoveAsync(object id)
    {
        var entity = await _entities.FindAsync(id);
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _entities.Remove(entity);
    }

    public void Update(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _entities.Update(entity);
    }

    public async Task UpdateAsync(object id)
    {
        var entity = await _entities.FindAsync(id);
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _entities.Update(entity);
    }
}