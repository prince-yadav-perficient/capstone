namespace OpsMind.Ai.Application.Contracts
{
    public interface IEmbeddingClient
    {
        Task<float[]> GenrateEmbeddingAsync(string text);
        Task<IReadOnlyList<float[]>> GenrateEmbeddingsAsync(IEnumerable<string> texts);
    }
}
