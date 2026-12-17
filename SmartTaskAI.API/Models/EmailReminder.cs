using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Models;

[BsonIgnoreExtraElements]
public sealed class EmailReminder : IMongoEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("taskId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string TaskId { get; set; } = string.Empty;

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("type")]
    public string Type { get; set; } = string.Empty;

    [BsonElement("sendAt")]
    public DateTime SendAt { get; set; }

    [BsonElement("sentAt")]
    public DateTime? SentAt { get; set; }

    [BsonElement("subject")]
    public string Subject { get; set; } = string.Empty;

    [BsonElement("body")]
    public string Body { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
