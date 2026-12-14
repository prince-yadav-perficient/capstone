using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Contracts;

namespace OpsMind.Ai.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatHistroyController : ControllerBase
    {
        public IChatStore _chatstore;

        public ChatHistroyController(IChatStore chatstore)
        {
            _chatstore = chatstore;
        }

        [HttpGet("chatHistory")]
        public async Task<IActionResult> getHistory()
        {
            var titles = await _chatstore.GetTitles();
            return Ok(titles);
        }

        [HttpGet("getmessages")]
        public async Task<IActionResult> getChats(Guid id)
        {
            var messages = await _chatstore.GetMessages(id);
            return Ok(messages);
        }
    }
}
