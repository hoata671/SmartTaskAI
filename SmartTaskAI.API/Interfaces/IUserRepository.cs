using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
