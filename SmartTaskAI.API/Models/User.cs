using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartTaskAI.API.Constants;
using SmartTaskAI.API.Interfaces;

namespace SmartTaskAI.API.Models;

[BsonIgnoreExtraElements]
public sealed class User : IMongoEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("fullName")]
    public string FullName { get; set; } = string.Empty;

    [BsonElement("email")]
    public string Email { get; set; } = string.Empty;

    [BsonElement("passwordHash")]
    public string PasswordHash { get; set; } = string.Empty;

    [BsonElement("role")]
    public string Role { get; set; } = UserRoles.User;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
