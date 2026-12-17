using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Interfaces;

public interface INotificationRepository : IRepository<Notification>
{
    Task<IReadOnlyCollection<Notification>> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<bool> MarkAsReadAsync(
        string id,
        string userId,
        CancellationToken cancellationToken = default);
}
