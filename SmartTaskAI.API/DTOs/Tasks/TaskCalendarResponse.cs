namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class TaskCalendarResponse
{
    public string View { get; init; } = string.Empty;

    public DateTime From { get; init; }

    public DateTime To { get; init; }

    public IReadOnlyCollection<TaskResponse> Tasks { get; init; } = Array.Empty<TaskResponse>();

    public IReadOnlyCollection<TaskCalendarGroupResponse> Groups { get; init; } =
        Array.Empty<TaskCalendarGroupResponse>();
}
