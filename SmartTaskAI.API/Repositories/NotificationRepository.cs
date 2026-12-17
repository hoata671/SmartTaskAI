using MongoDB.Driver;
using SmartTaskAI.API.Data;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Repositories;

public sealed class NotificationRepository : MongoRepository<Notification>, INotificationRepository
{
    public NotificationRepository(MongoDbContext context)
        : base(context.Notifications)
    {
    }

    public async Task<IReadOnlyCollection<Notification>> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(notification => notification.UserId == userId)
            .SortByDescending(notification => notification.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> MarkAsReadAsync(
        string id,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var update = Builders<Notification>.Update.Set(notification => notification.IsRead, true);
        var result = await Collection.UpdateOneAsync(
            notification => notification.Id == id && notification.UserId == userId,
            update,
            cancellationToken: cancellationToken);

        return result.IsAcknowledged && result.MatchedCount > 0;
    }

    public override Task<Notification> CreateAsync(
        Notification document,
        CancellationToken cancellationToken = default)
    {
        document.CreatedAt = DateTime.UtcNow;

        return base.CreateAsync(document, cancellationToken);
    }
}
