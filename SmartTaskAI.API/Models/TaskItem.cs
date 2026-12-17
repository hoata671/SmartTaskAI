using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Models;

[BsonIgnoreExtraElements]
public sealed class TaskItem : IMongoEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("title")]
    public string Title { get; set; } = string.Empty;

    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;

    [BsonElement("status")]
    public string Status { get; set; } = TaskStatuses.Pending;

    [BsonElement("priority")]
    public string Priority { get; set; } = TaskPriorities.Medium;

    [BsonElement("deadline")]
    public DateTime Deadline { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
