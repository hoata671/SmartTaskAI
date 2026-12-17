using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartTaskAI.API.DTOs.AI;
using SmartTaskAI.API.Helpers;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Services;

namespace SmartTaskAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("reminder")]
    public async Task<ActionResult<ApiResponse<AIInsightResponse>>> GenerateReminder(
        AIReminderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _aiService.GenerateRemindersAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return ToActionResult(result);
    }

    [HttpGet("suggestions")]
    public async Task<ActionResult<ApiResponse<AIInsightResponse>>> GetSuggestions(
        CancellationToken cancellationToken)
    {
        var result = await _aiService.GetSuggestionsAsync(
            GetCurrentUserId(),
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
