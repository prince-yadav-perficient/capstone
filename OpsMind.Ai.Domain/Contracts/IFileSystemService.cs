namespace OpsMind.Ai.Domain.Contracts
{
    public interface IFileSystemService
    {
        Task<string> createFileAsync(string relativePath, string content);
        Task<string> EditFileAsync(string relativePath, string content);
        Task<string> ReadFileAsync(string relativePath);
        Task<string> AppendToFileAsync(string relativePath, string content);
        string DeleteFile(string relativePath);
        IReadOnlyList<string> ListFiles(string relativePath);
        string CreateDirectory(string relativePath);
        Task<string> SaveFileAsync(
            string relativePath,
            Stream content,
            CancellationToken cancellationToken);
    }
}
