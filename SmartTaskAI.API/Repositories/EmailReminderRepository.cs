using MongoDB.Driver;
using SmartTaskAI.API.Data;
using SmartTaskAI.API.Interfaces;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Repositories;

public sealed class EmailReminderRepository : MongoRepository<EmailReminder>, IEmailReminderRepository
{
    public EmailReminderRepository(MongoDbContext context)
        : base(context.EmailReminders)
    {
    }

    public async Task<EmailReminder?> GetByTaskIdAndTypeAsync(
        string taskId,
        string type,
        CancellationToken cancellationToken = default)
    {
        return await Collection
            .Find(reminder => reminder.TaskId == taskId && reminder.Type == type)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<EmailReminder>> GetPendingDueAsync(
        DateTime now,
        CancellationToken cancellationToken = default)
    {
        return await Collection
            .Find(reminder => reminder.SentAt == null && reminder.SendAt <= now)
            .SortBy(reminder => reminder.SendAt)
            .Limit(25)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> MarkAsSentAsync(
        string id,
        DateTime sentAt,
        CancellationToken cancellationToken = default)
    {
        var update = Builders<EmailReminder>.Update.Set(reminder => reminder.SentAt, sentAt);
        var result = await Collection.UpdateOneAsync(
            reminder => reminder.Id == id,
            update,
            cancellationToken: cancellationToken);

        return result.IsAcknowledged && result.MatchedCount > 0;
    }
}
