using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Interfaces;

public interface IRevokedTokenRepository : IRepository<RevokedToken>
{
    Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default);

    Task<RevokedToken?> GetByJtiAsync(string jti, CancellationToken cancellationToken = default);
}
