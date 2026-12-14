using OllamaSharp;
using OllamaSharp.Models;
using OllamaSharp.Models.Chat;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Models.DTO;
using System.Text;
using System.Threading;

namespace OpsMind.Ai.Infrastructure.Services.Llm.Ollama
{
    public class OllamaLlmClient : ILlmClient
    {
        private OllamaApiClient _client;
        private ChatRequest _request;

        public OllamaLlmClient()
        {
            init();
        }

        public void init()
        {
            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:11434"),
                Timeout = TimeSpan.FromMinutes(5)  // Adjust based on your hardware, 5-10 minutes recommended
            };
            _client = new OllamaApiClient(httpClient, "qwen3.5:4b");

            _request = new ChatRequest
            {
                Model = "qwen3.5:4b",
                Messages = [],
                Think = false,
                Stream = false,
            };
        }

        public async Task<string> CompleteAsync(string Prompt)
        {
            var request = new GenerateRequest
            {
                Prompt = Prompt,
                Think = true,
                Stream = false
            };

            var res = _client.GenerateAsync(request);
            var sb = new StringBuilder();

            await foreach (var chuk in res)
            {
                sb.Append(chuk?.Response);
            }

            return sb.ToString();
        }

        public async Task<string> CompleteChatAsync(IReadOnlyList<ChatTurn> conversation)
        {
            throw new NotImplementedException();
        }

        public Task<string> InvokeTriageFunctionAsync(
            string functionName,
            string orderJson,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException(
                "Order-triage Semantic Kernel functions are only available with the configured Semantic Kernel client.");
        }

        public IAsyncEnumerable<ChatStreamChunk> StreamChatAsync(IReadOnlyList<ChatTurn> conversation)
        {
            throw new NotImplementedException();
        }

        public void BuildStructuredResponseFormat(string responseFormat)
        {
            throw new NotImplementedException();
        }
    }
}
