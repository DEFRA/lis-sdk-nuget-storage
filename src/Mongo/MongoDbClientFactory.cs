// <copyright file="MongoDbClientFactory.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Sdk.Storage.Mongo;

using Defra.Livestock.Sdk.Storage.Mongo.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

/// <summary>
/// Default <see cref="IMongoDbClientFactory"/> implementation that creates a single
/// <see cref="MongoClient"/> from <see cref="MongoConfig"/> and resolves the configured database.
/// </summary>
internal sealed class MongoDbClientFactory : IMongoDbClientFactory, IDisposable
{
    private readonly IMongoDatabase mongoDatabase;
    private readonly MongoClient client;
    private bool disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="MongoDbClientFactory"/> class.
    /// </summary>
    /// <param name="config">The MongoDB configuration options.</param>
    public MongoDbClientFactory(IOptions<MongoConfig> config)
    {
        client = new MongoClient(config.Value.DatabaseUri);
        mongoDatabase = client.GetDatabase(config.Value.DatabaseName);
    }

    /// <inheritdoc/>
    public IMongoCollection<T> GetCollection<T>(string collection)
    {
        return mongoDatabase.GetCollection<T>(collection);
    }

    /// <inheritdoc/>
    public IMongoClient GetClient()
    {
        return client;
    }

    /// <inheritdoc/>
    public IMongoDatabase GetDatabase()
    {
        return mongoDatabase;
    }

    /// <summary>
    /// Disposes the underlying <see cref="MongoClient"/>.
    /// </summary>
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        client.Dispose();
        disposed = true;
    }
}
