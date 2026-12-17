namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class TaskCalendarGroupResponse
{
    public DateTime Date { get; init; }

    public int Total { get; init; }

    public int Completed { get; init; }

    public int Pending { get; init; }

    public int InProgress { get; init; }

    public int Urgent { get; init; }

    public IReadOnlyCollection<TaskResponse> Tasks { get; init; } = Array.Empty<TaskResponse>();
}
