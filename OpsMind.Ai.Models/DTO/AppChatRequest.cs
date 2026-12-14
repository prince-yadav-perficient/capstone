namespace OpsMind.Ai.Models.DTO
{
    public class AppChatRequest
    {
        public Guid chatId { get; set; } = Guid.CreateVersion7();
        public string Message { get; set; }
    }
}
