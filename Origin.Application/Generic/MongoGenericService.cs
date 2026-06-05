using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Origin.Domain.Interfaces;

namespace Origin.Application.Generic;

public class MongoGenericService<TEntity> : IMongoGenericService<TEntity> where TEntity : class
{
    private readonly IMongoUnitOfWork _unitOfWork;
    private readonly IMongoCollection<TEntity> _collection;
    private readonly IMongoClient _mongoClient;
    private readonly IMongoDatabase _database;

    public MongoGenericService(IMongoUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        _mongoClient = new MongoClient(unitOfWork.GetConnectionString());
        _database = _mongoClient.GetDatabase(unitOfWork.GetDatabaseName());
        _collection = _database.GetCollection<TEntity>(typeof(TEntity).Name);
    }

    public IMongoCollection<TEntity> GetCollection() => _collection;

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
    public IFindFluent<TEntity, TEntity>? FindMany(FilterDefinition<TEntity> filter, string orderBy = "none",
        Expression<Func<TEntity, object>>? sortExpression = null,
        ObjectId? lastId = null,
        int perPage = 15,
        bool pagination = false)
    {
        SortDefinition<TEntity>? sortDef = null;
        FilterDefinition<TEntity>? paginationFilterDef = Builders<TEntity>.Filter.Empty;

        // sort the result
        if (!string.IsNullOrEmpty(orderBy))
        {
            if (orderBy.ToLower() == "asc")
                sortDef = Builders<TEntity>.Sort.Ascending(sortExpression);
            else if (orderBy.ToLower() == "desc")
                sortDef = Builders<TEntity>.Sort.Descending(sortExpression);
        }

        // pagination
        int? pageSize = perPage > 0 ? perPage : null;

        if (pagination &&
            lastId.HasValue)
            paginationFilterDef = Builders<TEntity>.Filter.Gt("_id", lastId);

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
    public async Task<IEnumerable<TEntity>> FindManyAsync(Expression<Func<TEntity, bool>> expression, CancellationToken? ct)
    {
        using var cursor = await _collection.FindAsync(expression,
            new FindOptions<TEntity> { BatchSize = 500 }).ConfigureAwait(false);

        var results = new List<TEntity>();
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
    public async Task<TEntity?> FindByIdAsync(ObjectId id, CancellationToken? ct)
    {
        var filterDef = Builders<TEntity>.Filter.Eq("_id", id);
        return await _collection.Find(filterDef).Limit(1).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Count documents with Filter Definition to filter the query
    /// </summary>
    /// <param name="filter">Filter Definition to applying filter on query</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Long documents count</returns>
    public async Task<long> CountAsync(FilterDefinition<TEntity> filter, CancellationToken? ct) =>
        await _collection.CountDocumentsAsync(filter, cancellationToken: ct ?? default);

    /// <summary>
    /// Fetch a document with Filter Definition as single document
    /// </summary>
    /// <param name="filter">Filter Definition to applying filter on query</param>
    /// <returns>Single document</returns>
    public async Task<TEntity?> FindOneAsync(FilterDefinition<TEntity> filter)
    {
        return await _collection.Find(filter)
            .Limit(1).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Fetch a document with expression as single document
    /// </summary>
    /// <param name="expression">Lambda Expression</param>
    /// <returns>Single document</returns>
    public async Task<TEntity?> FindOneAsync(Expression<Func<TEntity, bool>> expression)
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
    public async Task AddOneAsync(TEntity document, CancellationToken? ct)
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
    public async Task AddManyAsync(IEnumerable<TEntity> documents, CancellationToken? ct)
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
    public async Task<ReplaceOneResult> UpdateOneAsync(ObjectId id, TEntity document, CancellationToken? ct)
    {
        var filterDef = Builders<TEntity>.Filter.Eq("_id", id);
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
        var filterDef = Builders<TEntity>.Filter.Eq("_id", id);
        return await _collection.DeleteOneAsync(filterDef, ct ?? default);
    }
}
