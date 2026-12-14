namespace OpsMind.Ai.Models.DTO
{
    public class ChatStreamChunk
    {
        public string? delta { get; set; }
        public bool isComplete { get; set; }
        public string? finishReason { get; set; } = null;
        public string? fullResponse {get; set;} = string.Empty;
        public Guid chatId { get; set; }
    }
}
