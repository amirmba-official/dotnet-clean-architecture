using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Origin.Domain.Interfaces;

namespace Origin.Application.Generic;

public class GenericService<TEntity>(IUnitOfWork unitOfWork)
    : IGenericService<TEntity> where TEntity : class
{
    private readonly IGenericRepository<TEntity> _repository = unitOfWork.Repository<TEntity>();

    public async Task CreateAsync(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        try
        {
            await _repository.CreateAsync(entity);
            await unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("One or more error occurred in create entity.", ex);
        }
    }

    public IQueryable<TEntity> Get() => _repository.Get();

    public IQueryable<TEntity> Get(Expression<Func<TEntity, bool>> predicate) => _repository.Get(predicate);

    public async Task<TEntity?> GetByIdAsync(object id) => await _repository.GetByIdAsync(id);

    public async Task<TEntity?> GetEntityByAsync(Expression<Func<TEntity, bool>> predicate) => await _repository.GetEntityByAsync(predicate);

    public async Task RemoveAsync(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _repository.Remove(entity);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveAsync(object id)
    {
        await _repository.RemoveAsync(id);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateAsync(TEntity entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _repository.Update(entity);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateAsync(object id)
    {
        await _repository.UpdateAsync(id);
        await unitOfWork.SaveChangesAsync();
    }
}