using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Models.DTO;
using System.Text;
using System.Text.Json;

namespace OpsMind.Ai.Application.Services
{
    public class AgentService : IAgentService
    {
        private readonly ILlmClient _llm;
        private readonly IChatStore _sessionStore;
        private string _systemPrompt = $"""
                    You are OPSMIND, a helpful AI assistant.
                    Respond to all user query. You can use our tools and respond the tool name to user also.
            """;

        public AgentService(ILlmClient llm, IChatStore sessionStore)
        {
            _llm = llm;
            _sessionStore = sessionStore;
        }

        public void SetSystemPrompt(string systemPrompt) =>  _systemPrompt = systemPrompt;

        private async Task<ChatSession> CreateSession(Guid sessionId, string message)
        {
            var session = await _sessionStore.GetAsync(sessionId);

            if (session.Turns.Count == 0)
            {
                ChatTurn systemMessage = session.AddSystem(_systemPrompt);
                await _sessionStore.AddAsync(sessionId, systemMessage);
                await _sessionStore.createNewChat(sessionId, message);
            }

            ChatTurn userMessage = session.AddUser(message);
            await _sessionStore.AddAsync(sessionId, userMessage);

            session.LastActivityAt = DateTime.UtcNow;
            return session;
        }

        public async Task<AppChatResultEnvelop> chatAsync(string message)
        {
            string res = await _llm.CompleteAsync(message);

            return JsonSerializer.Deserialize<AppChatResultEnvelop>(
                res,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new JsonException("The model response did not contain a valid chat result.");
        }


        public async Task<(string Reply, int Count)> AskAsync(Guid sessionId, string message)
        {
            ChatSession session = await CreateSession(sessionId, message);


            var reply = await _llm.CompleteChatAsync(session.Turns);
            // var result = JsonSerializer.Deserialize<AppChatResultEnvelop>(
            //     reply,
            //     new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            //     ?? throw new JsonException("The model response did not contain a valid chat result.");

            ChatTurn userSession = session.AddAssistant(reply);

            await _sessionStore.AddAsync(sessionId, userSession);
            await _sessionStore.SaveAsync(session);

            return (reply, session.Turns.Count);
        }

        public async Task ClearSessionAsync(Guid sessionId)
        {
            await _sessionStore.DeleteAsync(sessionId);
        }

        public async IAsyncEnumerable<ChatStreamChunk> AskStreamAsync(Guid sessionId, string message)
        {
            var session = await CreateSession(sessionId, message);
            var buffer = new StringBuilder();
            try
            {
                string aiResposne = "";

                await foreach (var chunk in _llm.StreamChatAsync(session.Turns))
                {
                    if (!chunk.isComplete && chunk.delta is not null)
                    {
                        aiResposne += chunk.delta;

                        buffer.Append(chunk.delta);

                        yield return chunk;
                    }
                }

                ChatTurn userSession = session.AddAssistant(aiResposne);
                await _sessionStore.AddAsync(sessionId, userSession);
                await _sessionStore.SaveAsync(session);

            }
            finally
            {

                var fullReply = buffer.ToString();
                if (!string.IsNullOrEmpty(fullReply))
                {
                    session.AddAssistant(fullReply);
                    await _sessionStore.SaveAsync(session);
                }
            }

        }
    }
}
