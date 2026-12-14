using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Application.Contracts
{
    public interface IChatStore
    {
        Task AddAsync(Guid sessionId, ChatTurn message);
        Task<ChatSession> GetAsync(Guid sessionId);
        Task SaveAsync(ChatSession session);
        Task DeleteAsync(Guid sessionId);
        Task<ChatHeaderDbo> createNewChat(Guid id, string title);
        Task<List<ChatHeaderDbo>> GetTitles();
        Task<List<ChatTurn>> GetMessages(Guid id);
        Task<bool> DeleteMessages(Guid id);
    }
}
