namespace OpsMind.Ai.Application.Models.OrderTriage;

internal sealed class DraftGenerationResponse
{
    public string? OrderId { get; init; }
    public string? Summary { get; init; }
    public string? Priority { get; init; }
    public string? UpNext { get; init; }
}
