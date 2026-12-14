namespace OpsMind.Ai.Models.DTO
{
    public static class Roles
    {
        public const string User = "user";
        public const string System = "system";
        public const string Assistant = "assistant";
    }
    public static class Modes
    {
        public const string RAG = "rag";
        public const string Assistant = "assistant";
    }
    public class ChatSession
    {
        public Guid SessionId { get; set; }
        public List<ChatTurn> Turns { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime LastActivityAt { get; set; } = DateTime.Now;

        public ChatTurn AddUser(string message)
        {
            ChatTurn userTurn = new ChatTurn
            {
                Role = Roles.User,
                Content = message,
                ChatCount = Turns.Count
            };
            Turns.Add(userTurn);
            return userTurn;
        }

        public ChatTurn AddSystem(string message)
        {
            ChatTurn systemMessage = new ChatTurn
            {
                Role = Roles.System,
                Content = message,
                ChatCount = Turns.Count
            };
            Turns.Add(systemMessage);

            return systemMessage;
        }

        public ChatTurn AddAssistant(string message)
        {
            ChatTurn assistantTurn = new ChatTurn
            {
                Role = Roles.Assistant,
                Content = message,
                ChatCount = Turns.Count
            };
            Turns.Add(assistantTurn);
            return assistantTurn;
        }
    }
}
