using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IEmbeddingClient _embeddingClient;

        public ProductService(IProductRepository repository, IEmbeddingClient embeddingClient)
        {
            _repository = repository;
            _embeddingClient = embeddingClient;
        }

        public async Task<List<ProductDto>> Search(string item)
        {
            var embedding = await _embeddingClient.GenrateEmbeddingAsync(item);
            return (await _repository.SearchAsync(embedding)).ToList();
        }

        public async Task<ProductDto> AddProduct(ProductDto product)
        {
            var embedding = await _embeddingClient.GenrateEmbeddingAsync(product.Description);
            return await _repository.AddAsync(product, embedding);
        }
    }
}
