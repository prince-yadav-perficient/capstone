namespace OpsMind.Ai.Infrastructure.Services.Llm.Portkey
{
    public sealed class PortKeyOptions
    {
        public const string SectionName = "Portkey";
        public string ApiKey { get; set; } = "";
        public string BaseUrl { get; set; } = "https://portkeygateway.perficient.com/v1";
        public string Model { get; set; } = "@azure-openai/gpt-4o-mini";
        public string EmbeddingModel { get; set; } = "@azure-openai/text-embedding-3-small";
        public int MaxTokens { get; set; } = 512;
        public double Temperature { get; set; } = 0.3;
    }

    public static class PortkeyConstrant
    {
        public const string VECTOR_EXTENSION = "vector";
        public const int COLUMN_DIAMENTION = 1536;
        public const string COLUMN_TYPE = "vector(1536)";
    }
}
