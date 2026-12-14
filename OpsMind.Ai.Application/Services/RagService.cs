using Microsoft.AspNetCore.Http;
using OpsMind.Ai.Application.Contracts;

namespace OpsMind.Ai.Application.Services
{
    public class RagService : IRagService
    {
        private readonly IEmbeddingClient _client;
        public RagService(IEmbeddingClient client)
        {
            _client = client;
        }
        public async Task<string> saveDocument(IFormFile file)
        {
            var stream = file.OpenReadStream();
            var reader = new StreamReader(stream);
            string content = await reader.ReadToEndAsync();
            return content;

        }

        public Task<string> Search(string text)
        {
            throw new NotImplementedException();
        }
    }
}
