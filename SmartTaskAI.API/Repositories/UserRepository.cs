using MongoDB.Driver;
using SmartTaskAI.API.Data;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Repositories;

public sealed class UserRepository : MongoRepository<User>, IUserRepository
{
    public UserRepository(MongoDbContext context)
        : base(context.Users)
    {
    }

    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(user => user.Email == email.ToLowerInvariant())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public override Task<User> CreateAsync(User document, CancellationToken cancellationToken = default)
    {
        document.Email = document.Email.ToLowerInvariant();
        document.CreatedAt = DateTime.UtcNow;

        return base.CreateAsync(document, cancellationToken);
    }
}
