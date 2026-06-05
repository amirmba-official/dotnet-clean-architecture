using System;
using MongoDB.Driver;
using MongoDB;
using Microsoft.Extensions.Options;

namespace Origin.Infrastructure.Context;

public class AppMongoDbContext
{
    private readonly IMongoDatabase _database;
    public AppMongoDbContext(IOptions<AppMongoDbSettings> options)
    {
        var mongoClient = new MongoClient(options.Value.ConnectionString);
        _database = mongoClient.GetDatabase(options.Value.DatabaseName);
    }

    //public IMongoCollection<Chat> Chats => _database.GetCollection<Chat>(nameof(Chat));
}
