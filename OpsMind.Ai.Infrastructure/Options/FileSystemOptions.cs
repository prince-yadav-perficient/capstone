namespace OpsMind.Ai.Infrastructure.Options
{
    public class FileSystemOptions
    {
        public const string SectionName = "FileSandbox";
        public string RootPath { get; set; }
        public long MaxFileSizeBytes { get; set; }
        public IEnumerable<string> AllowedExtensions { get; set; }
    }
}
