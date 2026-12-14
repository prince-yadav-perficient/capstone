using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Application.Contracts
{
    public interface IAgentService
    {
        void SetSystemPrompt(string systemPrompt);
        Task<AppChatResultEnvelop> chatAsync(string message);
        Task<(string Reply, int Count)> AskAsync(Guid sessionId, string message);
        Task ClearSessionAsync(Guid sessionId);
        IAsyncEnumerable<ChatStreamChunk> AskStreamAsync(Guid sessionId, string message);
    }
}
