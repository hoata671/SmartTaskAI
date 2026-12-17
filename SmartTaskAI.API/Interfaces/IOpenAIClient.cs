using SmartTaskAI.API.DTOs.AI;

namespace SmartTaskAI.API.Interfaces;

public interface IOpenAIClient
{
    Task<OpenAITaskInsight> AnalyzeTasksAsync(
        string prompt,
        CancellationToken cancellationToken = default);
}
