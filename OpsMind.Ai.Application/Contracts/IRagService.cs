using Microsoft.AspNetCore.Http;

namespace OpsMind.Ai.Application.Contracts
{
    public interface IRagService
    {
        Task<string> saveDocument(IFormFile file);
        Task<string> Search(string text);
    }
}
