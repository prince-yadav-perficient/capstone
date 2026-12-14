using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Domain.Contracts;
using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FileSystemController : ControllerBase
    {
        private readonly IFileSystemService _fsService;
        private readonly IDocumentStore _dsService;

        public FileSystemController(IFileSystemService fsService, IDocumentStore dsService)
        {
            _fsService = fsService;
            _dsService = dsService;
        }
        
        [HttpPost("uploadFiles")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> uploadFiles(IFormFile[]? files, CancellationToken cancellationToken)
        {
            if (files is null || files.Length == 0 || files.Any(file => file.Length == 0))
            {
                return BadRequest("At least one non-empty file is required.");
            }

            var savedDocuments = new List<DocumentStoreDto>();
            foreach (var file in files)
            {
                var fileId = Guid.CreateVersion7();
                var originalName = Path.GetFileName(file.FileName);
                if (string.IsNullOrWhiteSpace(originalName))
                {
                    originalName = "upload";
                }

                var relativePath = Path.Combine("Files", fileId.ToString("N"));

                await using var content = file.OpenReadStream();
                var fullPath = await _fsService.SaveFileAsync(
                    relativePath,
                    content,
                    cancellationToken);

                var document = new OrderTrigateDocs
                {
                    id = fileId,
                    name = originalName,
                    size = file.Length,
                    path = fullPath
                };

                savedDocuments.Add(await _dsService.addDocuemnt(document));
            }

            return Ok(savedDocuments);
        }
        
    }
}