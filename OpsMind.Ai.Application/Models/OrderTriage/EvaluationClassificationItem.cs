using System.Text.Json.Serialization;

namespace OpsMind.Ai.Application.Models.OrderTriage;

internal sealed class EvaluationClassificationItem
{
    [JsonPropertyName("order_id")]
    public string? OrderId { get; init; }

    [JsonPropertyName("issue_type")]
    public string? IssueType { get; init; }
}
