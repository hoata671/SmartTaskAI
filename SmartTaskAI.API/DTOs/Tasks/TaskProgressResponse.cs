namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class TaskProgressResponse
{
    public int TotalTasks { get; init; }

    public int CompletedTasks { get; init; }

    public int PendingTasks { get; init; }

    public int InProgressTasks { get; init; }

    public int OverdueTasks { get; init; }

    public int DueTodayTasks { get; init; }

    public int UrgentTasks { get; init; }

    public double CompletionRate { get; init; }

    public double ProductivityScore { get; init; }

    public IReadOnlyCollection<WeeklyProductivityResponse> WeeklyProductivity { get; init; } =
        Array.Empty<WeeklyProductivityResponse>();

    public IReadOnlyCollection<PriorityDistributionResponse> PriorityDistribution { get; init; } =
        Array.Empty<PriorityDistributionResponse>();

    public IReadOnlyCollection<string> AiInsights { get; init; } = Array.Empty<string>();
}
