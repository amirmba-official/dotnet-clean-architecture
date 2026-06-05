using System;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Origin.Domain.Interfaces;
using Origin.Infrastructure.Context;

namespace Origin.Infrastructure.Repository;

public class MongoGenericRepository<T> : IMongoGenericRepository<T>, IDisposable where T : class
{
    private readonly IMongoCollection<T> _collection;
    private readonly IMongoClient _mongoClient;
    private readonly IMongoDatabase _database;
    private bool _disposed = false;

    public MongoGenericRepository(IOptions<AppMongoDbSettings> options)
    {
        _mongoClient = new MongoClient(options.Value.ConnectionString);
        _database = _mongoClient.GetDatabase(options.Value.DatabaseName);
        _collection = _database.GetCollection<T>(typeof(T).Name);
    }

    public IMongoCollection<T> GetCollection() => _collection;

    /// <summary>
    /// Fetch huge documents from database
    /// </summary>
    /// <param name="filter">MongoDB Filter Definition for applying filter on query</param>
    /// <param name="orderBy">Order by type for asc or desc to order the query documents</param>
    /// <param name="sortExpression">Property selection for sort the query documents</param>
    /// <param name="lastId">Previous document id that should use to fetch new page from database</param>
    /// <param name="perPage">Set limitation for each page</param>
    /// <param name="pagination">Set pagination status to fetch the documents as paged or return all documents</param>
    /// <returns>MongoDB IFinedFluent to manipulate and change structure before fetch documents from database</returns>
    public IFindFluent<T, T>? FindMany(FilterDefinition<T> filter, string orderBy = "none",
        Expression<Func<T, object>>? sortExpression = null,
        ObjectId? lastId = null,
        int perPage = 15,
        bool pagination = false)
    {
        SortDefinition<T>? sortDef = null;
        FilterDefinition<T>? paginationFilterDef = null;

        // sort the result
        if (!string.IsNullOrEmpty(orderBy))
        {
            if (orderBy.ToLower() == "asc")
                sortDef = Builders<T>.Sort.Ascending(sortExpression);
            else if (orderBy.ToLower() == "desc")
                sortDef = Builders<T>.Sort.Descending(sortExpression);
        }

        // pagination
        int? pageSize = perPage > 0 ? perPage : null;

        if (pagination &&
            lastId.HasValue)
            paginationFilterDef = Builders<T>.Filter.Gt("_id", lastId);

        var combinedFilterDef =
            filter &= paginationFilterDef;

        var cursor = _collection
            .Find(combinedFilterDef)
            .Sort(sortDef)
            .Limit(pageSize);

        return cursor;
    }

    /// <summary>
    /// Fetch no huge documents from database without FilterDefinition and use expression instead
    /// </summary>
    /// <param name="expression">Lambda expression to applying filter on query</param>
    /// <param name="ct">Cancellation Token to cancel the query operation on database</param>
    /// <returns>IEnumerable of entity and run query directly</returns>
    public async Task<IEnumerable<T>> FindManyAsync(Expression<Func<T, bool>> expression, CancellationToken? ct)
    {
        using var cursor = await _collection.FindAsync(expression,
            new FindOptions<T> { BatchSize = 500 }).ConfigureAwait(false);

        var results = new List<T>();
        while (await cursor.MoveNextAsync().ConfigureAwait(false))
        {
            results.AddRange(cursor.Current);
        }
        return results;
    }

    /// <summary>
    /// Fetch a document from database with object id
    /// </summary>
    /// <param name="id">Document Object Id</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Single document that equal with object id</returns>
    public async Task<T?> FindByIdAsync(ObjectId id, CancellationToken? ct)
    {
        var filterDef = Builders<T>.Filter.Eq("_id", id);
        return await _collection.Find(filterDef).Limit(1).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Count documents with Filter Definition to filter the query
    /// </summary>
    /// <param name="filter">Filter Definition to applying filter on query</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Long documents count</returns>
    public async Task<long> CountAsync(FilterDefinition<T> filter, CancellationToken? ct) =>
        await _collection.CountDocumentsAsync(filter, cancellationToken: ct ?? default);

    /// <summary>
    /// Fetch a document with Filter Definition as single document
    /// </summary>
    /// <param name="filter">Filter Definition to applying filter on query</param>
    /// <returns>Single document</returns>
    public async Task<T?> FindOneAsync(FilterDefinition<T> filter)
    {
        return await _collection.Find(filter)
            .Limit(1).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Fetch a document with expression as single document
    /// </summary>
    /// <param name="expression">Lambda Expression</param>
    /// <returns>Single document</returns>
    public async Task<T?> FindOneAsync(Expression<Func<T, bool>> expression)
    {
        return await _collection.Find(expression)
           .Limit(1).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Insert a new document to collection on database
    /// </summary>
    /// <param name="document">Collection document as new entity</param>
    /// <param name="ct">Cancellation Token</param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public async Task AddOneAsync(T document, CancellationToken? ct)
    {
        if (document == null)
            throw new ArgumentNullException(nameof(document));

        await _collection.InsertOneAsync(document,
            options: new InsertOneOptions { BypassDocumentValidation = false },
            cancellationToken: ct ?? default);
    }

    /// <summary>
    /// Insert many documents to collection on database
    /// </summary>
    /// <param name="documents">An IEnumerable of documents that you want to insert to database once</param>
    /// <param name="ct">Cancellation Token</param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public async Task AddManyAsync(IEnumerable<T> documents, CancellationToken? ct)
    {
        if (documents == null || documents.Count() == 0)
            throw new ArgumentNullException(nameof(documents));

        await _collection.InsertManyAsync(documents,
            options: null, ct ?? default);
    }

    /// <summary>
    /// Update a document content on database with document id
    /// </summary>
    /// <param name="id">Document object id</param>
    /// <param name="document">Updated document with new content</param>
    /// <param name="ct">Cancellation Token</param>
    /// <returns>ReplaceOnResult class</returns>
    public async Task<ReplaceOneResult> UpdateOneAsync(ObjectId id, T document, CancellationToken? ct)
    {
        var filterDef = Builders<T>.Filter.Eq("_id", id);
        return await _collection.ReplaceOneAsync(filterDef, document,
            options: new ReplaceOptions { IsUpsert = false },
            cancellationToken: ct ?? default);
    }

    /// <summary>
    /// Delete a document physically on database with document id
    /// </summary>
    /// <param name="id">Document object id</param>
    /// <param name="ct">Cancellation Token</param>
    /// <returns>DeleteResult class</returns>
    public async Task<DeleteResult> DeleteOneAsync(ObjectId id, CancellationToken? ct)
    {
        var filterDef = Builders<T>.Filter.Eq("_id", id);
        return await _collection.DeleteOneAsync(filterDef, ct ?? default);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                if (_mongoClient is IDisposable disposableClient)
                {
                    disposableClient.Dispose();
                }
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
