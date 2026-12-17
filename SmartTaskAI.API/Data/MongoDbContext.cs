using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SmartTaskAI.API.Configurations;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Data;

public sealed class MongoDbContext
{
    public MongoDbContext(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
    {
        var mongoDbSettings = settings.Value;
        Database = mongoClient.GetDatabase(mongoDbSettings.DatabaseName);

        Users = Database.GetCollection<User>(mongoDbSettings.UsersCollectionName);
        Tasks = Database.GetCollection<TaskItem>(mongoDbSettings.TasksCollectionName);
        Notifications = Database.GetCollection<Notification>(mongoDbSettings.NotificationsCollectionName);
        RevokedTokens = Database.GetCollection<RevokedToken>(mongoDbSettings.RevokedTokensCollectionName);
        EmailReminders = Database.GetCollection<EmailReminder>(mongoDbSettings.EmailRemindersCollectionName);
    }

    public IMongoDatabase Database { get; }

    public IMongoCollection<User> Users { get; }

    public IMongoCollection<TaskItem> Tasks { get; }

    public IMongoCollection<Notification> Notifications { get; }

    public IMongoCollection<RevokedToken> RevokedTokens { get; }

    public IMongoCollection<EmailReminder> EmailReminders { get; }
}
