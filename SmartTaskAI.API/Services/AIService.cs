using System.Text.Json;
using MongoDB.Bson;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.DTOs.AI;
using SmartTaskAI.API.DTOs.Notifications;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Services;

public sealed class AIService : IAIService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ITaskRepository _taskRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly IOpenAIClient _openAIClient;
    private readonly ILogger<AIService> _logger;

    public AIService(
        ITaskRepository taskRepository,
        INotificationRepository notificationRepository,
        IOpenAIClient openAIClient,
        ILogger<AIService> logger)
    {
        _taskRepository = taskRepository;
        _notificationRepository = notificationRepository;
        _openAIClient = openAIClient;
        _logger = logger;
    }

    public async Task<ServiceResult<AIInsightResponse>> GenerateRemindersAsync(
        string userId,
        AIReminderRequest request,
        CancellationToken cancellationToken = default)
    {
        var userValidation = ValidateUserId(userId);

        if (userValidation is not null)
        {
            return ServiceResult<AIInsightResponse>.Invalid(userValidation);
        }

        var deadline = DateTime.UtcNow.AddDays(request.LookAheadDays);
        var tasks = await _taskRepository.GetUpcomingAsync(userId, deadline, cancellationToken);
        var openTasks = tasks
            .Where(task => task.Status != TaskStatuses.Completed)
            .ToList();

        if (openTasks.Count == 0)
        {
            return ServiceResult<AIInsightResponse>.Success(
                new AIInsightResponse
                {
                    Recommendations = new[] { "No open upcoming tasks were found for the selected reminder window." }
                });
        }

        var insight = await AnalyzeTasksOrFallbackAsync(
            openTasks,
            "Generate deadline reminders and priority recommendations.",
            cancellationToken);

        var notifications = new List<NotificationResponse>();

        foreach (var reminder in insight.Reminders.Take(5))
        {
            var notification = await _notificationRepository.CreateAsync(
                new Notification
                {
                    UserId = userId,
                    Message = reminder,
                    Type = NotificationTypes.Ai,
                    IsRead = false
                },
                cancellationToken);

            notifications.Add(NotificationService.MapToResponse(notification));
        }

        return ServiceResult<AIInsightResponse>.Success(
            new AIInsightResponse
            {
                Recommendations = insight.Recommendations,
                Reminders = insight.Reminders,
                Notifications = notifications
            },
            "AI reminders generated successfully.");
    }

    public async Task<ServiceResult<AIInsightResponse>> GetSuggestionsAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var userValidation = ValidateUserId(userId);

        if (userValidation is not null)
        {
            return ServiceResult<AIInsightResponse>.Invalid(userValidation);
        }

        var tasks = await _taskRepository.GetByUserIdAsync(userId, cancellationToken);
        var openTasks = tasks
            .Where(task => task.Status != TaskStatuses.Completed)
            .Take(25)
            .ToList();

        if (openTasks.Count == 0)
        {
            return ServiceResult<AIInsightResponse>.Success(
                new AIInsightResponse
                {
                    Recommendations = new[] { "No open tasks were found. Add tasks with deadlines to receive AI suggestions." }
                });
        }

        var insight = await AnalyzeTasksOrFallbackAsync(
            openTasks,
            "Suggest priorities, overdue risk warnings, and productivity improvements.",
            cancellationToken);

        return ServiceResult<AIInsightResponse>.Success(
            new AIInsightResponse
            {
                Recommendations = insight.Recommendations,
                Reminders = insight.Reminders
            });
    }

    private static string? ValidateUserId(string userId)
    {
        return ObjectId.TryParse(userId, out _) ? null : "Invalid authenticated user id.";
    }

    private async Task<OpenAITaskInsight> AnalyzeTasksOrFallbackAsync(
        IReadOnlyCollection<TaskItem> tasks,
        string goal,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _openAIClient.AnalyzeTasksAsync(
                BuildPrompt(tasks, goal),
                cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "OpenAI analysis failed. Falling back to local AI-style task insights.");
            return BuildFallbackInsight(tasks);
        }
    }

    private static OpenAITaskInsight BuildFallbackInsight(IReadOnlyCollection<TaskItem> tasks)
    {
        var now = DateTime.UtcNow;
        var openTasks = tasks
            .Where(task => task.Status != TaskStatuses.Completed)
            .OrderBy(task => task.Deadline)
            .ToList();
        var overdueTasks = openTasks.Where(task => task.Deadline < now).ToList();
        var urgentTasks = openTasks.Where(task => task.Priority == TaskPriorities.Urgent).ToList();
        var nextTask = openTasks.FirstOrDefault();
        var recommendations = new List<string>();
        var reminders = new List<string>();

        if (overdueTasks.Count > 0)
        {
            recommendations.Add($"Co {overdueTasks.Count} task qua han. Hay xu ly task qua han gan nhat truoc.");
        }

        if (urgentTasks.Count > 0)
        {
            recommendations.Add($"Co {urgentTasks.Count} task urgent dang mo. Uu tien deadline som nhat.");
        }

        if (nextTask is not null)
        {
            recommendations.Add($"Task tiep theo nen lam: \"{nextTask.Title}\" truoc {ToVietnamTimeText(nextTask.Deadline)}.");
            reminders.Add($"Nhac viec: \"{nextTask.Title}\" sap den deadline luc {ToVietnamTimeText(nextTask.Deadline)}.");
        }

        if (recommendations.Count == 0)
        {
            recommendations.Add("Chua co task can uu tien. Hay tao task kem deadline de nhan goi y tot hon.");
        }

        return new OpenAITaskInsight
        {
            Recommendations = recommendations.Take(6).ToList(),
            Reminders = reminders.Take(6).ToList()
        };
    }

    private static string BuildPrompt(IReadOnlyCollection<TaskItem> tasks, string goal)
    {
        var now = DateTime.UtcNow;
        var taskData = tasks
            .OrderBy(task => task.Deadline)
            .Select(task => new
            {
                task.Id,
                task.Title,
                task.Description,
                task.Status,
                task.Priority,
                DeadlineUtc = task.Deadline,
                HoursUntilDeadline = Math.Round((task.Deadline - now).TotalHours, 1)
            })
            .ToList();

        return JsonSerializer.Serialize(
            new
            {
                Goal = goal,
                CurrentTimeUtc = now,
                Rules = new[]
                {
                    "Use only the task data in this JSON.",
                    "Do not mention task ids unless needed.",
                    "Keep every item short and actionable.",
                    "Warn about overdue or urgent tasks when present."
                },
                Tasks = taskData
            },
            JsonOptions);
    }

    private static string ToVietnamTimeText(DateTime utcDateTime)
    {
        return utcDateTime.ToUniversalTime().AddHours(7).ToString("HH:mm dd/MM/yyyy");
    }
}
