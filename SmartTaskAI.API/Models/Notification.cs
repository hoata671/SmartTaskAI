using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Models;

[BsonIgnoreExtraElements]
public sealed class Notification : IMongoEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("message")]
    public string Message { get; set; } = string.Empty;

    [BsonElement("type")]
    public string Type { get; set; } = NotificationTypes.Reminder;

    [BsonElement("isRead")]
    public bool IsRead { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
