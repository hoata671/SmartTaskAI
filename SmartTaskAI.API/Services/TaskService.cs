using MongoDB.Bson;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.DTOs.Tasks;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Services;

public sealed class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyCollection<TaskResponse>> GetAllAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(userId, cancellationToken);

        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<ServiceResult<TaskResponse>> GetByIdAsync(
        string userId,
        string taskId,
        CancellationToken cancellationToken = default)
    {
        var ownershipResult = await GetOwnedTaskAsync(userId, taskId, cancellationToken);

        if (ownershipResult.Status != ServiceResultStatus.Success || ownershipResult.Data is null)
        {
            return ServiceResult<TaskResponse>.FromStatus(ownershipResult.Status, ownershipResult.Message);
        }

        return ServiceResult<TaskResponse>.Success(MapToResponse(ownershipResult.Data));
    }

    public async Task<ServiceResult<TaskResponse>> CreateAsync(
        string userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(userId, out _))
        {
            return ServiceResult<TaskResponse>.Invalid("Invalid authenticated user id.");
        }

        var task = new TaskItem
        {
            UserId = userId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = TaskStatuses.Pending,
            Priority = Normalize(request.Priority),
            Deadline = ToUtc(request.Deadline)
        };

        var createdTask = await _taskRepository.CreateAsync(task, cancellationToken);

        return ServiceResult<TaskResponse>.Success(MapToResponse(createdTask), "Task created successfully.");
    }

    public async Task<ServiceResult<TaskResponse>> UpdateAsync(
        string userId,
        string taskId,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        var ownershipResult = await GetOwnedTaskAsync(userId, taskId, cancellationToken);

        if (ownershipResult.Status != ServiceResultStatus.Success || ownershipResult.Data is null)
        {
            return ServiceResult<TaskResponse>.FromStatus(ownershipResult.Status, ownershipResult.Message);
        }

        var task = ownershipResult.Data;
        task.Title = request.Title.Trim();
        task.Description = request.Description.Trim();
        task.Status = Normalize(request.Status);
        task.Priority = Normalize(request.Priority);
        task.Deadline = ToUtc(request.Deadline);

        var updated = await _taskRepository.UpdateAsync(taskId, task, cancellationToken);

        if (!updated)
        {
            return ServiceResult<TaskResponse>.NotFound("Task was not updated.");
        }

        var updatedTask = await _taskRepository.GetByIdAsync(taskId, cancellationToken);

        return ServiceResult<TaskResponse>.Success(
            MapToResponse(updatedTask ?? task),
            "Task updated successfully.");
    }

    public async Task<ServiceResult<object>> DeleteAsync(
        string userId,
        string taskId,
        CancellationToken cancellationToken = default)
    {
        var ownershipResult = await GetOwnedTaskAsync(userId, taskId, cancellationToken);

        if (ownershipResult.Status != ServiceResultStatus.Success)
        {
            return ServiceResult<object>.FromStatus(ownershipResult.Status, ownershipResult.Message);
        }

        var deleted = await _taskRepository.DeleteAsync(taskId, cancellationToken);

        if (!deleted)
        {
            return ServiceResult<object>.NotFound("Task was not deleted.");
        }

        return ServiceResult<object>.Success(new { }, "Task deleted successfully.");
    }

    public async Task<ServiceResult<TaskResponse>> UpdateStatusAsync(
        string userId,
        string taskId,
        UpdateTaskStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var ownershipResult = await GetOwnedTaskAsync(userId, taskId, cancellationToken);

        if (ownershipResult.Status != ServiceResultStatus.Success || ownershipResult.Data is null)
        {
            return ServiceResult<TaskResponse>.FromStatus(ownershipResult.Status, ownershipResult.Message);
        }

        var task = ownershipResult.Data;
        task.Status = Normalize(request.Status);

        var updated = await _taskRepository.UpdateAsync(taskId, task, cancellationToken);

        if (!updated)
        {
            return ServiceResult<TaskResponse>.NotFound("Task status was not updated.");
        }

        var updatedTask = await _taskRepository.GetByIdAsync(taskId, cancellationToken);

        return ServiceResult<TaskResponse>.Success(
            MapToResponse(updatedTask ?? task),
            "Task status updated successfully.");
    }

    public async Task<ServiceResult<TaskCalendarResponse>> GetCalendarAsync(
        string userId,
        TaskCalendarQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(userId, out _))
        {
            return ServiceResult<TaskCalendarResponse>.Invalid("Invalid authenticated user id.");
        }

        var view = Normalize(query.View);
        var anchorDate = ToUtc(query.Date ?? DateTime.UtcNow).Date;
        var (from, to) = GetCalendarRange(view, anchorDate);

        if (from == default || to == default)
        {
            return ServiceResult<TaskCalendarResponse>.Invalid("Calendar view must be day, week, or month.");
        }

        var tasks = await _taskRepository.GetByUserIdAndDeadlineRangeAsync(
            userId,
            from,
            to,
            cancellationToken);

        var taskResponses = tasks.Select(MapToResponse).ToList();
        var groups = taskResponses
            .GroupBy(task => task.Deadline.Date)
            .OrderBy(group => group.Key)
            .Select(group =>
            {
                var groupTasks = group.OrderBy(task => task.Deadline).ToList();

                return new TaskCalendarGroupResponse
                {
                    Date = group.Key,
                    Total = groupTasks.Count,
                    Completed = groupTasks.Count(task => task.Status == TaskStatuses.Completed),
                    Pending = groupTasks.Count(task => task.Status == TaskStatuses.Pending),
                    InProgress = groupTasks.Count(task => task.Status == TaskStatuses.InProgress),
                    Urgent = groupTasks.Count(task => task.Priority == TaskPriorities.Urgent),
                    Tasks = groupTasks
                };
            })
            .ToList();

        return ServiceResult<TaskCalendarResponse>.Success(
            new TaskCalendarResponse
            {
                View = view,
                From = from,
                To = to,
                Tasks = taskResponses,
                Groups = groups
            });
    }

    public async Task<ServiceResult<TaskProgressResponse>> GetProgressAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (!ObjectId.TryParse(userId, out _))
        {
            return ServiceResult<TaskProgressResponse>.Invalid("Invalid authenticated user id.");
        }

        var tasks = await _taskRepository.GetByUserIdAsync(userId, cancellationToken);
        var now = DateTime.UtcNow;
        var today = now.Date;
        var total = tasks.Count;
        var completed = tasks.Count(task => task.Status == TaskStatuses.Completed);
        var pending = tasks.Count(task => task.Status == TaskStatuses.Pending);
        var inProgress = tasks.Count(task => task.Status == TaskStatuses.InProgress);
        var overdue = tasks.Count(task =>
            task.Status != TaskStatuses.Completed &&
            task.Deadline < now);
        var dueToday = tasks.Count(task =>
            task.Status != TaskStatuses.Completed &&
            task.Deadline.Date == today);
        var urgent = tasks.Count(task =>
            task.Status != TaskStatuses.Completed &&
            task.Priority == TaskPriorities.Urgent);
        var completionRate = CalculatePercentage(completed, total);
        var productivityScore = CalculateProductivityScore(completionRate, overdue, urgent, total);

        var weeklyProductivity = BuildWeeklyProductivity(tasks, today);
        var priorityDistribution = BuildPriorityDistribution(tasks, total);
        var aiInsights = BuildAiInsights(
            total,
            completed,
            overdue,
            dueToday,
            urgent,
            completionRate,
            productivityScore);

        return ServiceResult<TaskProgressResponse>.Success(
            new TaskProgressResponse
            {
                TotalTasks = total,
                CompletedTasks = completed,
                PendingTasks = pending,
                InProgressTasks = inProgress,
                OverdueTasks = overdue,
                DueTodayTasks = dueToday,
                UrgentTasks = urgent,
                CompletionRate = completionRate,
                ProductivityScore = productivityScore,
                WeeklyProductivity = weeklyProductivity,
                PriorityDistribution = priorityDistribution,
                AiInsights = aiInsights
            });
    }

    private async Task<ServiceResult<TaskItem>> GetOwnedTaskAsync(
        string userId,
        string taskId,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(userId, out _))
        {
            return ServiceResult<TaskItem>.Invalid("Invalid authenticated user id.");
        }

        if (!ObjectId.TryParse(taskId, out _))
        {
            return ServiceResult<TaskItem>.Invalid("Invalid task id.");
        }

        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);

        if (task is null)
        {
            return ServiceResult<TaskItem>.NotFound("Task not found.");
        }

        if (!string.Equals(task.UserId, userId, StringComparison.Ordinal))
        {
            return ServiceResult<TaskItem>.Forbidden("You do not have permission to access this task.");
        }

        return ServiceResult<TaskItem>.Success(task);
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id ?? string.Empty,
            UserId = task.UserId,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            Deadline = task.Deadline,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToLowerInvariant();
    }

    private static DateTime ToUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }

    private static (DateTime From, DateTime To) GetCalendarRange(string view, DateTime anchorDate)
    {
        return view switch
        {
            CalendarViews.Day => (anchorDate, anchorDate.AddDays(1).AddTicks(-1)),
            CalendarViews.Week => GetWeekRange(anchorDate),
            CalendarViews.Month => GetMonthRange(anchorDate),
            _ => (default, default)
        };
    }

    private static (DateTime From, DateTime To) GetWeekRange(DateTime anchorDate)
    {
        var daysFromMonday = ((int)anchorDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        var from = anchorDate.AddDays(-daysFromMonday);

        return (from, from.AddDays(7).AddTicks(-1));
    }

    private static (DateTime From, DateTime To) GetMonthRange(DateTime anchorDate)
    {
        var from = new DateTime(anchorDate.Year, anchorDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        return (from, from.AddMonths(1).AddTicks(-1));
    }

    private static double CalculatePercentage(int count, int total)
    {
        if (total == 0)
        {
            return 0;
        }

        return Math.Round(count * 100d / total, 2);
    }

    private static double CalculateProductivityScore(
        double completionRate,
        int overdue,
        int urgent,
        int total)
    {
        if (total == 0)
        {
            return 0;
        }

        var overduePenalty = CalculatePercentage(overdue, total) * 0.6;
        var urgentPenalty = CalculatePercentage(urgent, total) * 0.2;
        var score = completionRate - overduePenalty - urgentPenalty + 20;

        return Math.Round(Math.Clamp(score, 0, 100), 2);
    }

    private static IReadOnlyCollection<WeeklyProductivityResponse> BuildWeeklyProductivity(
        IReadOnlyCollection<TaskItem> tasks,
        DateTime today)
    {
        var startDate = today.AddDays(-6);

        return Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var date = startDate.AddDays(offset);
                var dayTasks = tasks
                    .Where(task => task.Deadline.Date == date)
                    .ToList();
                var completed = dayTasks.Count(task => task.Status == TaskStatuses.Completed);

                return new WeeklyProductivityResponse
                {
                    Date = date,
                    Total = dayTasks.Count,
                    Completed = completed,
                    CompletionRate = CalculatePercentage(completed, dayTasks.Count)
                };
            })
            .ToList();
    }

    private static IReadOnlyCollection<PriorityDistributionResponse> BuildPriorityDistribution(
        IReadOnlyCollection<TaskItem> tasks,
        int total)
    {
        var priorities = new[] { TaskPriorities.Low, TaskPriorities.Medium, TaskPriorities.Urgent };

        return priorities
            .Select(priority =>
            {
                var count = tasks.Count(task => task.Priority == priority);

                return new PriorityDistributionResponse
                {
                    Priority = priority,
                    Count = count,
                    Percentage = CalculatePercentage(count, total)
                };
            })
            .ToList();
    }

    private static IReadOnlyCollection<string> BuildAiInsights(
        int total,
        int completed,
        int overdue,
        int dueToday,
        int urgent,
        double completionRate,
        double productivityScore)
    {
        if (total == 0)
        {
            return new[]
            {
                "No task data yet. Create tasks with realistic deadlines to receive useful productivity insights."
            };
        }

        var insights = new List<string>();

        if (overdue > 0)
        {
            insights.Add($"{overdue} task(s) are overdue. Review deadlines and finish the highest-impact overdue work first.");
        }

        if (urgent > 0)
        {
            insights.Add($"{urgent} urgent task(s) are still open. Focus on urgent work before adding new tasks.");
        }

        if (dueToday > 0)
        {
            insights.Add($"{dueToday} task(s) are due today. Block time now to reduce deadline risk.");
        }

        if (completionRate >= 80)
        {
            insights.Add("Completion rate is strong. Keep current planning habits and protect time for complex tasks.");
        }
        else if (completionRate < 40)
        {
            insights.Add("Completion rate is low. Break large tasks into smaller actions and limit active work in progress.");
        }

        if (productivityScore < 50)
        {
            insights.Add("Productivity score is under target. Prioritize overdue and urgent tasks before low-priority work.");
        }

        if (completed == total)
        {
            insights.Add("All tracked tasks are completed. Set the next monthly goal to maintain momentum.");
        }

        return insights
            .Distinct(StringComparer.Ordinal)
            .Take(4)
            .ToList();
    }
}
