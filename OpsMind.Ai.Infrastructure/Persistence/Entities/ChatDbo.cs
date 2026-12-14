using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.EntityFrameworkCore;

namespace OpsMind.Ai.Infrastructure.Persistence.Entities
{
    [Collection("chats")]
    public class ChatDbo
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public Guid chatId { get; set; }
        public DateTime createdAt { get; set; }
        public string? Role { get; set; }
        public string? message { get; set; }
        public int messageCount { get; set; }
    }
}
