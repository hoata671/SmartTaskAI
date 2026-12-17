namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class WeeklyProductivityResponse
{
    public DateTime Date { get; init; }

    public int Total { get; init; }

    public int Completed { get; init; }

    public double CompletionRate { get; init; }
}
