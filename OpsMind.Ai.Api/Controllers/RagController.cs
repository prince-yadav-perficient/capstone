using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Contracts;

namespace OpsMind.Ai.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RagController : ControllerBase
    {
        private readonly IRagService _rag;
        public RagController(IRagService rag)
        {
            _rag = rag;
        }

        [HttpPost("uploadDoc")]

        public async Task<IActionResult> uploadDoc(IFormFile file)
        {
            try
            {
                if (file.FileName.Split(".").Last() == "txt")
                {
                    var result = await _rag.saveDocument(file);

                    return Ok(result);
                }
                return BadRequest("unable to read file");

            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
    }
}
