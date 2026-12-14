using System.Text.Json.Serialization;

namespace OpsMind.Ai.Application.Models.OrderTriage;

internal sealed class EvaluationClassificationResponse
{
    [JsonPropertyName("items")]
    public List<EvaluationClassificationItem>? Items { get; init; }
}
