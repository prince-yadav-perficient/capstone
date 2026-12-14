namespace OpsMind.Ai.Models.DTO
{
    public class ChatTurn
    {
        public int ChatCount { get; set; }
        public string Role { get; set; }
        public string Content { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.Now;
    }
}
