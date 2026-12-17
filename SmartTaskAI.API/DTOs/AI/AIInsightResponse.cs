using SmartTaskAI.API.DTOs.Notifications;

namespace SmartTaskAI.API.DTOs.AI;

public sealed class AIInsightResponse
{
    public IReadOnlyCollection<string> Recommendations { get; init; } = Array.Empty<string>();

    public IReadOnlyCollection<string> Reminders { get; init; } = Array.Empty<string>();

    public IReadOnlyCollection<NotificationResponse> Notifications { get; init; } =
        Array.Empty<NotificationResponse>();
}
