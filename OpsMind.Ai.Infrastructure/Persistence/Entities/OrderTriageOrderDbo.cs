using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.EntityFrameworkCore;

namespace OpsMind.Ai.Infrastructure.Persistence.Entities;

[Collection("order_triage_orders")]
public class OrderTriageOrderDbo
{
    [BsonId]
    public ObjectId Id { get; set; }
    public Guid DocumentId { get; set; }
    public string OrderId { get; set; } = string.Empty;
    public string CustomerTier { get; set; } = string.Empty;
    public string TextNote { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string IssueType { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string RouteTo { get; set; } = string.Empty;
    public string? Agent { get; set; }
    public string AuditRationale { get; set; } = string.Empty;
    public bool InjectionDetected { get; set; }
    public string? MatchedDirective { get; set; }
    public string ModelCallStatus { get; set; } = "ok";
    public string? ModelCallError { get; set; }
    public string? ResponseModelCallStatus { get; set; }
    public string? ResponseModelCallError { get; set; }
    public string? GeneratedResponseJson { get; set; }
}
