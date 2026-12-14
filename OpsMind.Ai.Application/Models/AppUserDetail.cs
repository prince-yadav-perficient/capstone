namespace OpsMind.Ai.Application.Models
{
    public class AppUserDetail
    {
        public Guid UserId { get; set; } = Guid.NewGuid();
        public Guid sessionId { get; set; }
    }
}
