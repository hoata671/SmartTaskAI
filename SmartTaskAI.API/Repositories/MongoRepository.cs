using MongoDB.Driver;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Repositories;

public abstract class MongoRepository<TDocument> : IRepository<TDocument>
    where TDocument : IMongoEntity
{
    protected MongoRepository(IMongoCollection<TDocument> collection)
    {
        Collection = collection;
    }

    protected IMongoCollection<TDocument> Collection { get; }

    public virtual async Task<IReadOnlyCollection<TDocument>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(FilterDefinition<TDocument>.Empty)
            .ToListAsync(cancellationToken);
    }

    public virtual async Task<TDocument?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(document => document.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<TDocument> CreateAsync(
        TDocument document,
        CancellationToken cancellationToken = default)
    {
        await Collection.InsertOneAsync(document, cancellationToken: cancellationToken);
        return document;
    }

    public virtual async Task<bool> UpdateAsync(
        string id,
        TDocument document,
        CancellationToken cancellationToken = default)
    {
        document.Id = id;

        var result = await Collection.ReplaceOneAsync(
            existing => existing.Id == id,
            document,
            cancellationToken: cancellationToken);

        return result.IsAcknowledged && result.MatchedCount > 0;
    }

    public virtual async Task<bool> DeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        var result = await Collection.DeleteOneAsync(
            document => document.Id == id,
            cancellationToken);

        return result.IsAcknowledged && result.DeletedCount > 0;
    }
}
