using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartTaskAI.API.DTOs.Notifications;
using SmartTaskAI.API.Helpers;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Services;

namespace SmartTaskAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<NotificationResponse>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var notifications = await _notificationService.GetByUserIdAsync(
            GetCurrentUserId(),
            cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<NotificationResponse>>.Ok(notifications));
    }

    [HttpPatch("read/{id}")]
    public async Task<ActionResult<ApiResponse<NotificationResponse>>> MarkAsRead(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _notificationService.MarkAsReadAsync(
            GetCurrentUserId(),
            id,
            cancellationToken);

        return ToActionResult(result);
    }

    private string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }

    private ActionResult<ApiResponse<T>> ToActionResult<T>(ServiceResult<T> result)
    {
        return result.Status switch
        {
            ServiceResultStatus.Success when result.Data is not null =>
                Ok(ApiResponse<T>.Ok(result.Data, result.Message)),
            ServiceResultStatus.NotFound =>
                NotFound(ApiResponse<T>.Fail(result.Message)),
            ServiceResultStatus.Forbidden =>
                StatusCode(StatusCodes.Status403Forbidden, ApiResponse<T>.Fail(result.Message)),
            ServiceResultStatus.Invalid =>
                BadRequest(ApiResponse<T>.Fail(result.Message)),
            _ => BadRequest(ApiResponse<T>.Fail(result.Message))
        };
    }
}
