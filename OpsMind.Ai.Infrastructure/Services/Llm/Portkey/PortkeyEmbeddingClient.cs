using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Embeddings;
using OpsMind.Ai.Application.Contracts;
using System.ClientModel;
using System.ClientModel.Primitives;

namespace OpsMind.Ai.Infrastructure.Services.Llm.Portkey
{
    public class PortkeyEmbeddingClient : IEmbeddingClient
    {
        private readonly EmbeddingClient _clinet;
        public PortkeyEmbeddingClient(IOptions<PortKeyOptions> options)
        {
            var opt = options.Value;

            var clientOptions = new OpenAIClientOptions
            {
                Endpoint = new Uri(opt.BaseUrl)
            };

            clientOptions.AddPolicy(
                new PortkeyHeaderPolicy(opt.ApiKey),
                PipelinePosition.PerCall
                );
            var openAiClinet = new OpenAIClient(
                new ApiKeyCredential("dummy"),
                clientOptions);

            _clinet = openAiClinet.GetEmbeddingClient(opt.EmbeddingModel);
        }
        public async Task<float[]> GenrateEmbeddingAsync(string text)
        {
            var result = await _clinet.GenerateEmbeddingAsync(text);

            return result.Value.ToFloats().ToArray();
        }

        public async Task<IReadOnlyList<float[]>> GenrateEmbeddingsAsync(IEnumerable<string> texts)
        {
            var list = texts.ToList();

            var result = await _clinet.GenerateEmbeddingsAsync(list);

            return result.Value
                .Select(e => e.ToFloats().ToArray())
                .ToList();
        }
    }
}
