using OpsMind.Ai.Models.DTO;
using System.Threading;

namespace OpsMind.Ai.Application.Contracts
{
    public interface ILlmClient
    {
        Task<string> CompleteAsync(string Prompt);
        void BuildStructuredResponseFormat(string responseFormat);
        Task<string> CompleteChatAsync(IReadOnlyList<ChatTurn> conversation);
        Task<string> InvokeTriageFunctionAsync(
            string functionName,
            string orderJson,
            CancellationToken cancellationToken = default);
        IAsyncEnumerable<ChatStreamChunk> StreamChatAsync(IReadOnlyList<ChatTurn> conversation);
    }
}
