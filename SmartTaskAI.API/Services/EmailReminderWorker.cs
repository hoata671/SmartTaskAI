using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Services;

public sealed class EmailReminderWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailReminderWorker> _logger;

    public EmailReminderWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<EmailReminderWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                await EnsureReminderSchedulesAsync(scope.ServiceProvider, stoppingToken);
                await SendDueRemindersAsync(scope.ServiceProvider, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Email reminder worker failed.");
            }

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private static async Task EnsureReminderSchedulesAsync(
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var taskRepository = services.GetRequiredService<ITaskRepository>();
        var reminderRepository = services.GetRequiredService<IEmailReminderRepository>();
        var tasks = await taskRepository.GetAllAsync(cancellationToken);
        var now = DateTime.UtcNow;

        foreach (var task in tasks.Where(task =>
                     task.Status != TaskStatuses.Completed &&
                     task.Deadline > now &&
                     !string.IsNullOrWhiteSpace(task.Id)))
        {
            await EnsureReminderAsync(
                reminderRepository,
                task,
                EmailReminderTypes.Ai,
                CalculateAiSendAt(task, now),
                BuildAiSubject(task),
                BuildAiBody(task),
                cancellationToken);

            await EnsureReminderAsync(
                reminderRepository,
                task,
                EmailReminderTypes.Deadline,
                CalculateDeadlineSendAt(task, now),
                "SmartTask AI - Sap toi deadline",
                $"Task \"{task.Title}\" sap toi deadline luc {ToVietnamTimeText(task.Deadline)}. Hay hoan thanh ngay neu co the.",
                cancellationToken);
        }
    }

    private static async Task EnsureReminderAsync(
        IEmailReminderRepository reminderRepository,
        TaskItem task,
        string type,
        DateTime sendAt,
        string subject,
        string body,
        CancellationToken cancellationToken)
    {
        var existingReminder = await reminderRepository.GetByTaskIdAndTypeAsync(
            task.Id!,
            type,
            cancellationToken);

        if (existingReminder is not null)
        {
            return;
        }

        await reminderRepository.CreateAsync(
            new EmailReminder
            {
                TaskId = task.Id!,
                UserId = task.UserId,
                Type = type,
                SendAt = sendAt,
                Subject = subject,
                Body = body
            },
            cancellationToken);
    }

    private static async Task SendDueRemindersAsync(
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var reminderRepository = services.GetRequiredService<IEmailReminderRepository>();
        var userRepository = services.GetRequiredService<IUserRepository>();
        var taskRepository = services.GetRequiredService<ITaskRepository>();
        var emailSender = services.GetRequiredService<IEmailSender>();
        var now = DateTime.UtcNow;
        var reminders = await reminderRepository.GetPendingDueAsync(now, cancellationToken);

        foreach (var reminder in reminders)
        {
            var user = await userRepository.GetByIdAsync(reminder.UserId, cancellationToken);
            var task = await taskRepository.GetByIdAsync(reminder.TaskId, cancellationToken);

            if (user is null ||
                task is null ||
                task.Status == TaskStatuses.Completed ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                await reminderRepository.MarkAsSentAsync(reminder.Id!, now, cancellationToken);
                continue;
            }

            await emailSender.SendAsync(user.Email, reminder.Subject, reminder.Body, cancellationToken);
            await reminderRepository.MarkAsSentAsync(reminder.Id!, now, cancellationToken);
        }
    }

    private static DateTime CalculateAiSendAt(TaskItem task, DateTime now)
    {
        var timeToDeadline = task.Deadline - now;
        var offset = task.Priority switch
        {
            TaskPriorities.Urgent => TimeSpan.FromHours(1),
            TaskPriorities.Medium => TimeSpan.FromHours(3),
            _ => TimeSpan.FromHours(12)
        };

        if (timeToDeadline <= TimeSpan.FromMinutes(20))
        {
            return now.AddMinutes(1);
        }

        var sendAt = task.Deadline - offset;

        if (sendAt <= now)
        {
            sendAt = now.AddMinutes(2);
        }

        return sendAt;
    }

    private static DateTime CalculateDeadlineSendAt(TaskItem task, DateTime now)
    {
        var sendAt = task.Deadline - TimeSpan.FromMinutes(10);

        return sendAt <= now ? now.AddMinutes(1) : sendAt;
    }

    private static string BuildAiSubject(TaskItem task)
    {
        return task.Priority == TaskPriorities.Urgent
            ? "SmartTask AI - Task quan trong can lam som"
            : "SmartTask AI - Goi y thoi diem lam task";
    }

    private static string BuildAiBody(TaskItem task)
    {
        var timing = task.Priority switch
        {
            TaskPriorities.Urgent => "nen bat dau ngay hoac trong vong 1 gio",
            TaskPriorities.Medium => "nen sap xep lam trong hom nay",
            _ => "nen len lich truoc deadline de tranh don viec"
        };

        return $"AI danh gia task \"{task.Title}\" muc {task.Priority}: {timing}. Deadline: {ToVietnamTimeText(task.Deadline)}.";
    }

    private static string ToVietnamTimeText(DateTime utcDateTime)
    {
        var vietnamTime = utcDateTime.ToUniversalTime().AddHours(7);

        return vietnamTime.ToString("HH:mm dd/MM/yyyy");
    }
}
