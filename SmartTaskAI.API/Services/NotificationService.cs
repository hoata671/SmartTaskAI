using MongoDB.Bson;
using SmartTaskAI.API.DTOs.Notifications;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Services;

public sealed class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;

    public NotificationService(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<IReadOnlyCollection<NotificationResponse>> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(userId, out _))
        {
            return Array.Empty<NotificationResponse>();
        }

        var notifications = await _notificationRepository.GetByUserIdAsync(userId, cancellationToken);

        return notifications.Select(MapToResponse).ToList();
    }

    public async Task<ServiceResult<NotificationResponse>> MarkAsReadAsync(
        string userId,
        string notificationId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(userId, out _))
        {
            return ServiceResult<NotificationResponse>.Invalid("Invalid authenticated user id.");
        }

        if (!ObjectId.TryParse(notificationId, out _))
        {
            return ServiceResult<NotificationResponse>.Invalid("Invalid notification id.");
        }

        var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);

        if (notification is null)
        {
            return ServiceResult<NotificationResponse>.NotFound("Notification not found.");
        }

        if (!string.Equals(notification.UserId, userId, StringComparison.Ordinal))
        {
            return ServiceResult<NotificationResponse>.Forbidden(
                "You do not have permission to access this notification.");
        }

        await _notificationRepository.MarkAsReadAsync(notificationId, userId, cancellationToken);
        notification.IsRead = true;

        return ServiceResult<NotificationResponse>.Success(
            MapToResponse(notification),
            "Notification marked as read.");
    }

    public static NotificationResponse MapToResponse(Notification notification)
    {
        return new NotificationResponse
        {
            Id = notification.Id ?? string.Empty,
            UserId = notification.UserId,
            Message = notification.Message,
            Type = notification.Type,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt
        };
    }
}
