using System.Text.Json.Serialization;

namespace OpsMind.Ai.Models.DTO
{
    // ---- leaf blocks ------------------------------------------------------

    public class AppTextResult
    {
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("subTitle")] public string? SubTitle { get; set; }
        [JsonPropertyName("paragraph")] public string? Paragraph { get; set; }
        [JsonPropertyName("html")] public string? Html { get; set; }
    }

    public class AppChatPoints
    {
        [JsonPropertyName("header")] public string? Header { get; set; }
        [JsonPropertyName("points")] public List<string> Points { get; set; } = new();
    }

    // Single file — matches items of codes.files
    public class AppCodeFile
    {
        [JsonPropertyName("technology")] public string? Technology { get; set; }
        [JsonPropertyName("fileName")] public string? FileName { get; set; }
        [JsonPropertyName("code")] public string? Code { get; set; }
    }

    // codes block wraps files
    public class AppCodeResult
    {
        [JsonPropertyName("files")] public List<AppCodeFile> Files { get; set; } = new();
    }

    // ---- one segment = exactly ONE non-null block -------------------------

    public class AppChatResult
    {
        [JsonPropertyName("content")] public AppTextResult? Content { get; set; }
        [JsonPropertyName("points")] public AppChatPoints? Points { get; set; }
        [JsonPropertyName("codes")] public AppCodeResult? Codes { get; set; }
        [JsonPropertyName("summary")] public AppTextResult? Summary { get; set; }
    }

    public class AppChatResultEnvelop
    {
        [JsonPropertyName("aiResponse")]
        public List<AppChatResult> AiResponse { get; set; } = new();
    }
    public class AppChatResponse
    {
        public int MessageHistroy { get; set; }
        public Guid sessionid { get; set; }
        public dynamic Message { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.Now;
    }
}
