using Microsoft.AspNetCore.Mvc;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public IProductService _service;
        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost("addItem")]
        public async Task<IActionResult> addItem([FromBody] ProductDto product)
        {
            var item = await _service.AddProduct(product);
            return Ok(item);
        }

        [HttpPost("addItems")]
        public async Task<IActionResult> addItems([FromBody] List<ProductDto> products)
        {
            var items = new List<ProductDto>();
            foreach (var product in products)
            {
                var item = await _service.AddProduct(product);
                items.Add(item);
            }

            return Ok(items);
        }

        [HttpGet("getItem")]
        public async Task<IActionResult> getItem(string text)
        {
            var item = await _service.Search(text);
            return Ok(item);
        }
    }
}
