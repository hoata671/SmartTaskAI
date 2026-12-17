using SmartTaskAI.API.DTOs.Tasks;
using SmartTaskAI.API.Services;

namespace SmartTaskAI.API.Interfaces;

public interface ITaskService
{
    Task<IReadOnlyCollection<TaskResponse>> GetAllAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TaskResponse>> GetByIdAsync(
        string userId,
        string taskId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TaskResponse>> CreateAsync(
        string userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TaskResponse>> UpdateAsync(
        string userId,
        string taskId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<object>> DeleteAsync(
        string userId,
        string taskId,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TaskResponse>> UpdateStatusAsync(
        string userId,
        string taskId,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TaskCalendarResponse>> GetCalendarAsync(
        string userId,
        TaskCalendarQuery query,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<TaskProgressResponse>> GetProgressAsync(
        string userId,
        CancellationToken cancellationToken = default);
}
