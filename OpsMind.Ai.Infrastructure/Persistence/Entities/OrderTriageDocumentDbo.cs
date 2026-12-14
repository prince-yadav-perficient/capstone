using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.EntityFrameworkCore;

namespace OpsMind.Ai.Infrastructure.Persistence.Entities;

[Collection("order_triage_documents")]
public class OrderTriageDocumentDbo
{
    [BsonId]
    public ObjectId Id { get; set; }
    public Guid FileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public long Size { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool Processed { get; set; }
}
