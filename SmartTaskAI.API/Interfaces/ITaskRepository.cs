using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Interfaces;

public interface ITaskRepository : IRepository<TaskItem>
{
    Task<IReadOnlyCollection<TaskItem>> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskItem>> GetByUserIdAndDeadlineRangeAsync(
        string userId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<TaskItem>> GetUpcomingAsync(
        string userId,
        DateTime deadline,
        CancellationToken cancellationToken = default);
}
