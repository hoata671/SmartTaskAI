using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Models;

[BsonIgnoreExtraElements]
public sealed class RevokedToken : IMongoEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("jti")]
    public string Jti { get; set; } = string.Empty;

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;

    [BsonElement("expiresAt")]
    public DateTime ExpiresAt { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
