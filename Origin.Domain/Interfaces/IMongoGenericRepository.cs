using System;
using System.Linq.Expressions;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Origin.Domain.Interfaces;

public interface IMongoGenericRepository<T> where T : class
{
    IMongoCollection<T> GetCollection();
    IFindFluent<T, T>? FindMany(FilterDefinition<T> filter, string orderBy = "none",
        Expression<Func<T, object>>? sortExpression = null,
        ObjectId? lastId = null,
        int perPage = 15,
        bool pagination = false);
    Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression, CancellationToken? ct);
    Task<T?> FindByIdAsync(ObjectId id, CancellationToken? ct);
    Task<T?> FindOneAsync(FilterDefinition<T> filter);
    Task<T?> FindOneAsync(Expression<Func<T, bool>> expression);
    Task<long> CountAsync(FilterDefinition<T> filter, CancellationToken? ct);
    Task AddOneAsync(T document, CancellationToken? ct);
    Task AddManyAsync(IEnumerable<T> documents, CancellationToken? ct);
    Task<ReplaceOneResult> UpdateOneAsync(ObjectId id, T document, CancellationToken? ct);
    Task<DeleteResult> DeleteOneAsync(ObjectId id, CancellationToken? ct);
}
