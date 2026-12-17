using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SmartTaskAI.API.DTOs.Tasks;
using SmartTaskAI.API.Helpers;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Services;

namespace SmartTaskAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyCollection<TaskResponse>>>> GetAll(
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var tasks = await _taskService.GetAllAsync(userId, cancellationToken);

        return Ok(ApiResponse<IReadOnlyCollection<TaskResponse>>.Ok(tasks));
    }

    [HttpGet("calendar")]
    public async Task<ActionResult<ApiResponse<TaskCalendarResponse>>> GetCalendar(
        [FromQuery] TaskCalendarQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.GetCalendarAsync(GetCurrentUserId(), query, cancellationToken);

        return ToActionResult(result);
    }

    [HttpGet("progress")]
    public async Task<ActionResult<ApiResponse<TaskProgressResponse>>> GetProgress(
        CancellationToken cancellationToken)
    {
        var result = await _taskService.GetProgressAsync(GetCurrentUserId(), cancellationToken);

        return ToActionResult(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TaskResponse>>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.GetByIdAsync(GetCurrentUserId(), id, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskResponse>>> Create(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.CreateAsync(GetCurrentUserId(), request, cancellationToken);

        if (result.Status != ServiceResultStatus.Success || result.Data is null)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Data.Id },
            ApiResponse<TaskResponse>.Ok(result.Data, result.Message));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TaskResponse>>> Update(
        string id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.UpdateAsync(GetCurrentUserId(), id, request, cancellationToken);

        return ToActionResult(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.DeleteAsync(GetCurrentUserId(), id, cancellationToken);

        return ToActionResult(result);
    }

    [HttpPatch("status/{id}")]
    public async Task<ActionResult<ApiResponse<TaskResponse>>> UpdateStatus(
        string id,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _taskService.UpdateStatusAsync(GetCurrentUserId(), id, request, cancellationToken);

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
