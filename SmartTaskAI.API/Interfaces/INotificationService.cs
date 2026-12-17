using SmartTaskAI.API.DTOs.Notifications;
using SmartTaskAI.API.Services;

namespace SmartTaskAI.API.Interfaces;

public interface INotificationService
{
    Task<IReadOnlyCollection<NotificationResponse>> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<NotificationResponse>> MarkAsReadAsync(
        string userId,
        string notificationId,
        CancellationToken cancellationToken = default);
}
