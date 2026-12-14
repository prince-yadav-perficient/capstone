using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Application.Models;
using OpsMind.Ai.Models.DTO;
using System.Text.Json;

namespace OpsMind.Ai.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController : ControllerBase
    {
        private readonly IAgentService _agent;
        private readonly IAppContext<AppUserDetail> _appContext;
        private static readonly JsonSerializerOptions JsonOpts =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public AiController(IAgentService agent, IAppContext<AppUserDetail> appContext)
        {
            _agent = agent;
            _appContext = appContext;
        }

        [HttpPost("llmChat")]
        public async Task<IActionResult> llmChat([FromBody] AppChatRequest request)
        {
            var result = await _agent.chatAsync(request.Message);
            AppChatResponse res = new AppChatResponse
            {
                Message = result,
            };

            return Ok(res);

        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] AppChatRequest request)
        {
            AppUserDetail user = _appContext.Get();
            user.sessionId = request.chatId;
            _appContext.Set(user);

            var (Reply, count) = await _agent.AskAsync(request.chatId, request.Message);


            AppChatResponse res = new AppChatResponse
            {
                sessionid = request.chatId,
                Message = Reply,
                MessageHistroy = count,
            };
            return Ok(res);
        }

        [HttpGet("clear-session/{chatId}")]
        public async Task<IActionResult> ClearSession(Guid chatId)
        {
            await _agent.ClearSessionAsync(chatId);
            return Ok(new { Message = "Session cleared successfully." });
        }

        [HttpPost("steam")]
        public async Task ChatStream([FromBody] AppChatRequest request)
        {

            AppUserDetail user = _appContext.Get();
            user.sessionId = request.chatId;
            _appContext.Set(user);

            Response.Headers["Content-Type"] = "text/event-stream";
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["Connection"] = "keep-alive";
            Response.Headers["X-Accel-Buffering"] = "no";
            string userResponse = "";

            try
            {
                await foreach (ChatStreamChunk chunk in _agent.AskStreamAsync(request.chatId, request.Message))
                {
                    userResponse += chunk.delta;
                    chunk.chatId = request.chatId;
                    chunk.fullResponse = userResponse;
                    await Response.WriteAsync($"{JsonSerializer.Serialize(chunk)}\n\n");
                    await Response.Body.FlushAsync();

                    
                }
                await Response.WriteAsync($"{JsonSerializer.Serialize(
                    new ChatStreamChunk
                    {
                        delta = null,
                        isComplete = true,
                        finishReason = "Completed",
                        chatId = request.chatId
                    }
                )}");
                await Response.Body.FlushAsync();
                
            }
            catch (Exception ex)
            {
                await Response.WriteAsync($"data: {JsonSerializer.Serialize(ex.Message)}\n\n");
                await Response.Body.FlushAsync();
            }
        }
    }
}
