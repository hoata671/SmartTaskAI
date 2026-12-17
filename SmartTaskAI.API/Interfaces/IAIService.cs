using SmartTaskAI.API.DTOs.AI;
using SmartTaskAI.API.Services;

namespace SmartTaskAI.API.Interfaces;

public interface IAIService
{
    Task<ServiceResult<AIInsightResponse>> GenerateRemindersAsync(
        string userId,
        AIReminderRequest request,
        CancellationToken cancellationToken = default);

    Task<ServiceResult<AIInsightResponse>> GetSuggestionsAsync(
        string userId,
        CancellationToken cancellationToken = default);
}
