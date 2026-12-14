using Microsoft.EntityFrameworkCore;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Infrastructure.Persistence.Contexts;
using OpsMind.Ai.Infrastructure.Persistence.Entities;
using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Infrastructure.Services
{
    public class ChatStore : IChatStore
    {
        private readonly MongoContext _mongoContext;
        private readonly PgContext _pgContext;

        public ChatStore(MongoContext mongocontext, PgContext pgContext)
        {
            _mongoContext = mongocontext;
            _pgContext = pgContext;
        }

        private async Task addToDb(Guid chatId, ChatTurn message)
        {
            ChatDbo _message = new ChatDbo
            {
                message = message.Content,
                Role = message.Role,
                chatId = chatId,
                createdAt = DateTime.Now,
                messageCount = message.ChatCount
            };
            await _mongoContext.chats.AddAsync(_message);
        }

        public async Task<ChatHeaderDbo> createNewChat(Guid id, string title)
        {
            ChatTitleDbo _record = new ChatTitleDbo
            {
                Id = id,
                Title = title
            };
            await _pgContext.chats.AddAsync(_record);
            await _pgContext.SaveChangesAsync();

            return new ChatHeaderDbo
            {
                Id = _record.Id,
                Title = _record.Title
            };

        }

        public async Task DeleteAsync(Guid sessionId)
        {
            ChatDbo dbo = new ChatDbo();
            _mongoContext.chats.Remove(dbo);
        }

        public async Task<ChatSession> GetAsync(Guid sessionId)
        {
            ChatSession _chatSession = new ChatSession();
            _chatSession.SessionId = sessionId;
            List<ChatDbo> _chats = await _mongoContext.chats
                .Where(x => x.chatId == sessionId)
                .OrderBy(x => x.createdAt)
                .ToListAsync();
            if (_chats.Count() < 1)
            {
                return _chatSession;
            }
            List<ChatTurn> chats = new();
            foreach (var _chat in _chats)
            {
                ChatTurn _turn = new ChatTurn
                {
                    Role = _chat.Role,
                    Content = _chat.message,
                    TimeStamp = _chat.createdAt
                };
                chats.Add(_turn);
            }
            _chatSession.Turns = chats;
            _chatSession.CreatedAt = _chats.First().createdAt;
            _chatSession.LastActivityAt = _chats.Last().createdAt;

            return _chatSession;
        }

        public async Task SaveAsync(ChatSession sessionId)
        {
            await _mongoContext.SaveChangesAsync();
        }

        public async Task AddAsync(Guid sessionId, ChatTurn message)
        {
            await addToDb(sessionId, message);
        }

        public async Task<List<ChatHeaderDbo>> GetTitles()
        {
            var collection = await _pgContext.chats
                .OrderByDescending(x => x.CreatedOn)
                .Select(chat => new ChatHeaderDbo
                {
                    Id = chat.Id,
                    Title = chat.Title,
                    CreatedOn = chat.CreatedOn.LocalDateTime,
                }).ToListAsync();

            return collection;

        }

        public async Task<List<ChatTurn>> GetMessages(Guid id)
        {
            var collection = await _mongoContext.chats
                                .AsNoTracking()
                                .Where(x => x.chatId == id)
                                .OrderBy(x => x.createdAt)
                                .Skip(1)
                                .Select(x => new ChatTurn
                                {
                                    Role = x.Role,
                                    Content = x.message,
                                    TimeStamp = x.createdAt,
                                    ChatCount = x.messageCount
                                })
                                .ToListAsync();

            return collection;

        }

        public async Task<bool> DeleteMessages(Guid id)
        {
            try
            {
                var chatHistory = await _pgContext.chats.Where(x => x.Id == id).FirstOrDefaultAsync();
                var collection = await _mongoContext.chats
                                    .AsNoTracking()
                                    .Where(x => x.chatId == id)
                                    .ToListAsync();

                _mongoContext.chats.RemoveRange(collection);
                if (chatHistory != null)
                {
                    _pgContext.chats.Remove(chatHistory);
                    await _pgContext.SaveChangesAsync();
                }

                await _mongoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
