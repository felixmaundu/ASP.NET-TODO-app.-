using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TodoMinimalApi.Models;

public class TodoItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }          // string for MongoDB _id

    public string? Title { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}