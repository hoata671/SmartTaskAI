using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Interfaces;

public interface IEmailReminderRepository : IRepository<EmailReminder>
{
    Task<EmailReminder?> GetByTaskIdAndTypeAsync(
        string taskId,
        string type,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<EmailReminder>> GetPendingDueAsync(
        DateTime now,
        CancellationToken cancellationToken = default);

    Task<bool> MarkAsSentAsync(
        string id,
        DateTime sentAt,
        CancellationToken cancellationToken = default);
}
