using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartTaskAI.API.Configurations;
using SmartTaskAI.API.Models;

namespace SmartTaskAI.API.Data;

public sealed class MongoDbIndexInitializer : IHostedService
{
    private readonly MongoDbContext _context;
    private readonly MongoDbSettings _settings;

    public MongoDbIndexInitializer(MongoDbContext context, IOptions<MongoDbSettings> settings)
    {
        _context = context;
        _settings = settings.Value;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await EnsureCollectionsAsync(cancellationToken);
        await EnsureIndexesAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private async Task EnsureCollectionsAsync(CancellationToken cancellationToken)
    {
        await EnsureCollectionAsync(
            _settings.UsersCollectionName,
            CreateUsersValidator(),
            cancellationToken);

        await EnsureCollectionAsync(
            _settings.TasksCollectionName,
            CreateTasksValidator(),
            cancellationToken);

        await EnsureCollectionAsync(
            _settings.NotificationsCollectionName,
            CreateNotificationsValidator(),
            cancellationToken);

        await EnsureCollectionAsync(
            _settings.RevokedTokensCollectionName,
            CreateRevokedTokensValidator(),
            cancellationToken);

        await EnsureCollectionAsync(
            _settings.EmailRemindersCollectionName,
            CreateEmailRemindersValidator(),
            cancellationToken);
    }

    private async Task EnsureCollectionAsync(
        string collectionName,
        BsonDocument validator,
        CancellationToken cancellationToken)
    {
        var collections = await _context.Database
            .ListCollectionNames()
            .ToListAsync(cancellationToken);

        if (collections.Contains(collectionName, StringComparer.Ordinal))
        {
            await UpdateCollectionValidatorAsync(collectionName, validator, cancellationToken);
            return;
        }

        var options = new CreateCollectionOptions<BsonDocument>
        {
            Validator = new BsonDocumentFilterDefinition<BsonDocument>(validator),
            ValidationLevel = DocumentValidationLevel.Moderate,
            ValidationAction = DocumentValidationAction.Error
        };

        await _context.Database.CreateCollectionAsync(
            collectionName,
            options,
            cancellationToken);
    }

    private async Task UpdateCollectionValidatorAsync(
        string collectionName,
        BsonDocument validator,
        CancellationToken cancellationToken)
    {
        var command = new BsonDocument
        {
            ["collMod"] = collectionName,
            ["validator"] = validator,
            ["validationLevel"] = "moderate",
            ["validationAction"] = "error"
        };

        await _context.Database.RunCommandAsync<BsonDocument>(
            command,
            cancellationToken: cancellationToken);
    }

    private async Task EnsureIndexesAsync(CancellationToken cancellationToken)
    {
        await _context.Users.Indexes.CreateOneAsync(
            new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(user => user.Email),
                new CreateIndexOptions { Unique = true, Name = "ux_users_email" }),
            cancellationToken: cancellationToken);

        await _context.Tasks.Indexes.CreateManyAsync(
            new[]
            {
                new CreateIndexModel<TaskItem>(
                    Builders<TaskItem>.IndexKeys.Ascending(task => task.UserId),
                    new CreateIndexOptions { Name = "ix_tasks_userId" }),
                new CreateIndexModel<TaskItem>(
                    Builders<TaskItem>.IndexKeys.Ascending(task => task.Deadline),
                    new CreateIndexOptions { Name = "ix_tasks_deadline" }),
                new CreateIndexModel<TaskItem>(
                    Builders<TaskItem>.IndexKeys
                        .Ascending(task => task.UserId)
                        .Ascending(task => task.Deadline),
                    new CreateIndexOptions { Name = "ix_tasks_userId_deadline" })
            },
            cancellationToken);

        await _context.Notifications.Indexes.CreateManyAsync(
            new[]
            {
                new CreateIndexModel<Notification>(
                    Builders<Notification>.IndexKeys.Ascending(notification => notification.UserId),
                    new CreateIndexOptions { Name = "ix_notifications_userId" }),
                new CreateIndexModel<Notification>(
                    Builders<Notification>.IndexKeys
                        .Ascending(notification => notification.UserId)
                        .Descending(notification => notification.CreatedAt),
                    new CreateIndexOptions { Name = "ix_notifications_userId_createdAt" })
            },
            cancellationToken);

        await _context.RevokedTokens.Indexes.CreateManyAsync(
            new[]
            {
                new CreateIndexModel<RevokedToken>(
                    Builders<RevokedToken>.IndexKeys.Ascending(token => token.Jti),
                    new CreateIndexOptions { Unique = true, Name = "ux_revoked_tokens_jti" }),
                new CreateIndexModel<RevokedToken>(
                    Builders<RevokedToken>.IndexKeys.Ascending(token => token.ExpiresAt),
                    new CreateIndexOptions { ExpireAfter = TimeSpan.Zero, Name = "ttl_revoked_tokens_expiresAt" })
            },
            cancellationToken);

        await _context.EmailReminders.Indexes.CreateManyAsync(
            new[]
            {
                new CreateIndexModel<EmailReminder>(
                    Builders<EmailReminder>.IndexKeys
                        .Ascending(reminder => reminder.TaskId)
                        .Ascending(reminder => reminder.Type),
                    new CreateIndexOptions { Unique = true, Name = "ux_email_reminders_taskId_type" }),
                new CreateIndexModel<EmailReminder>(
                    Builders<EmailReminder>.IndexKeys
                        .Ascending(reminder => reminder.SentAt)
                        .Ascending(reminder => reminder.SendAt),
                    new CreateIndexOptions { Name = "ix_email_reminders_sentAt_sendAt" })
            },
            cancellationToken);
    }

    private static BsonDocument CreateUsersValidator()
    {
        return new BsonDocument
        {
            ["$jsonSchema"] = new BsonDocument
            {
                ["bsonType"] = "object",
                ["required"] = new BsonArray { "fullName", "email", "passwordHash", "role", "createdAt" },
                ["properties"] = new BsonDocument
                {
                    ["fullName"] = new BsonDocument("bsonType", "string"),
                    ["email"] = new BsonDocument("bsonType", "string"),
                    ["passwordHash"] = new BsonDocument("bsonType", "string"),
                    ["role"] = new BsonDocument
                    {
                        ["enum"] = new BsonArray { "user" }
                    },
                    ["createdAt"] = new BsonDocument("bsonType", "date")
                }
            }
        };
    }

    private static BsonDocument CreateTasksValidator()
    {
        return new BsonDocument
        {
            ["$jsonSchema"] = new BsonDocument
            {
                ["bsonType"] = "object",
                ["required"] = new BsonArray
                {
                    "userId",
                    "title",
                    "description",
                    "status",
                    "priority",
                    "deadline",
                    "createdAt",
                    "updatedAt"
                },
                ["properties"] = new BsonDocument
                {
                    ["userId"] = new BsonDocument("bsonType", "objectId"),
                    ["title"] = new BsonDocument("bsonType", "string"),
                    ["description"] = new BsonDocument("bsonType", "string"),
                    ["status"] = new BsonDocument
                    {
                        ["enum"] = new BsonArray { "pending", "in-progress", "completed" }
                    },
                    ["priority"] = new BsonDocument
                    {
                        ["enum"] = new BsonArray { "low", "medium", "urgent" }
                    },
                    ["deadline"] = new BsonDocument("bsonType", "date"),
                    ["createdAt"] = new BsonDocument("bsonType", "date"),
                    ["updatedAt"] = new BsonDocument("bsonType", "date")
                }
            }
        };
    }

    private static BsonDocument CreateNotificationsValidator()
    {
        return new BsonDocument
        {
            ["$jsonSchema"] = new BsonDocument
            {
                ["bsonType"] = "object",
                ["required"] = new BsonArray { "userId", "message", "type", "isRead", "createdAt" },
                ["properties"] = new BsonDocument
                {
                    ["userId"] = new BsonDocument("bsonType", "objectId"),
                    ["message"] = new BsonDocument("bsonType", "string"),
                    ["type"] = new BsonDocument
                    {
                        ["enum"] = new BsonArray { "ai", "reminder", "deadline" }
                    },
                    ["isRead"] = new BsonDocument("bsonType", "bool"),
                    ["createdAt"] = new BsonDocument("bsonType", "date")
                }
            }
        };
    }

    private static BsonDocument CreateRevokedTokensValidator()
    {
        return new BsonDocument
        {
            ["$jsonSchema"] = new BsonDocument
            {
                ["bsonType"] = "object",
                ["required"] = new BsonArray { "jti", "userId", "expiresAt", "createdAt" },
                ["properties"] = new BsonDocument
                {
                    ["jti"] = new BsonDocument("bsonType", "string"),
                    ["userId"] = new BsonDocument("bsonType", "objectId"),
                    ["expiresAt"] = new BsonDocument("bsonType", "date"),
                    ["createdAt"] = new BsonDocument("bsonType", "date")
                }
            }
        };
    }

    private static BsonDocument CreateEmailRemindersValidator()
    {
        return new BsonDocument
        {
            ["$jsonSchema"] = new BsonDocument
            {
                ["bsonType"] = "object",
                ["required"] = new BsonArray
                {
                    "taskId",
                    "userId",
                    "type",
                    "sendAt",
                    "subject",
                    "body",
                    "createdAt"
                },
                ["properties"] = new BsonDocument
                {
                    ["taskId"] = new BsonDocument("bsonType", "objectId"),
                    ["userId"] = new BsonDocument("bsonType", "objectId"),
                    ["type"] = new BsonDocument
                    {
                        ["enum"] = new BsonArray { "ai", "deadline" }
                    },
                    ["sendAt"] = new BsonDocument("bsonType", "date"),
                    ["sentAt"] = new BsonDocument
                    {
                        ["bsonType"] = new BsonArray { "date", "null" }
                    },
                    ["subject"] = new BsonDocument("bsonType", "string"),
                    ["body"] = new BsonDocument("bsonType", "string"),
                    ["createdAt"] = new BsonDocument("bsonType", "date")
                }
            }
        };
    }
}
