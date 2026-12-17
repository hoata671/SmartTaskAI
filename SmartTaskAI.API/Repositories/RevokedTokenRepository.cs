using MongoDB.Driver;
using SmartTaskAI.API.Data;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Repositories;

public sealed class RevokedTokenRepository : MongoRepository<RevokedToken>, IRevokedTokenRepository
{
    public RevokedTokenRepository(MongoDbContext context)
        : base(context.RevokedTokens)
    {
    }

    public async Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default)
    {
        return await Collection.Find(token => token.Jti == jti)
            .AnyAsync(cancellationToken);
    }

    public async Task<RevokedToken?> GetByJtiAsync(string jti, CancellationToken cancellationToken = default)
    {
        return await Collection.Find(token => token.Jti == jti)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public override Task<RevokedToken> CreateAsync(
        RevokedToken document,
        CancellationToken cancellationToken = default)
    {
        document.CreatedAt = DateTime.UtcNow;

        return base.CreateAsync(document, cancellationToken);
    }
}
