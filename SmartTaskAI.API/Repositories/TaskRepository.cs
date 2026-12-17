using MongoDB.Driver;
using SmartTaskAI.API.Data;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Repositories;

public sealed class TaskRepository : MongoRepository<TaskItem>, ITaskRepository
{
    public TaskRepository(MongoDbContext context)
        : base(context.Tasks)
    {
    }

    public async Task<IReadOnlyCollection<TaskItem>> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(task => task.UserId == userId)
            .SortBy(task => task.Deadline)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TaskItem>> GetByUserIdAndDeadlineRangeAsync(
        string userId,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken = default)
    {
        return await Collection.Find(task =>
                task.UserId == userId &&
                task.Deadline >= from &&
                task.Deadline <= to)
            .SortBy(task => task.Deadline)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TaskItem>> GetUpcomingAsync(
        string userId,
        DateTime deadline,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return await Collection.Find(task =>
                task.UserId == userId &&
                task.Deadline >= now &&
                task.Deadline <= deadline)
            .SortBy(task => task.Deadline)
            .ToListAsync(cancellationToken);
    }

    public override Task<TaskItem> CreateAsync(TaskItem document, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        document.CreatedAt = now;
        document.UpdatedAt = now;

        return base.CreateAsync(document, cancellationToken);
    }

    public override Task<bool> UpdateAsync(string id, TaskItem document, CancellationToken cancellationToken = default)
    {
        document.UpdatedAt = DateTime.UtcNow;

        return base.UpdateAsync(id, document, cancellationToken);
    }
}
