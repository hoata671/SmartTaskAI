namespace SmartTaskAI.API.Interfaces;

public interface IRepository<TDocument>
    where TDocument : IMongoEntity
{
    Task<IReadOnlyCollection<TDocument>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TDocument?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<TDocument> CreateAsync(TDocument document, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(string id, TDocument document, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
