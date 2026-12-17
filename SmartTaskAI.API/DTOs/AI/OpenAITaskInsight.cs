namespace SmartTaskAI.API.DTOs.AI;

public sealed class OpenAITaskInsight
{
    public IReadOnlyCollection<string> Recommendations { get; init; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Reminders { get; init; } = Array.Empty<string>();
}
