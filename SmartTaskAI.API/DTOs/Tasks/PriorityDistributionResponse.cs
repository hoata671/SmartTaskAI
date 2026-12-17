namespace SmartTaskAI.API.DTOs.Tasks;

public sealed class PriorityDistributionResponse
{
    public string Priority { get; init; } = string.Empty;

    public int Count { get; init; }

    public double Percentage { get; init; }
}
