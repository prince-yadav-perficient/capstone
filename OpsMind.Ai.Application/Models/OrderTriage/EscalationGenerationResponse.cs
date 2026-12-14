namespace OpsMind.Ai.Application.Models.OrderTriage;

internal sealed class EscalationGenerationResponse
{
    public string? OrderId { get; init; }
    public string? Summary { get; init; }
    public string? EscalationReason { get; init; }
    public string? Priority { get; init; }
    public string[]? RedFlags { get; init; }
    public DateTimeOffset? ResolveBy { get; init; }
}
