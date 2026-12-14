using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Application.Contracts
{
    public interface IProductService
    {
        Task<List<ProductDto>> Search(string item);
        Task<ProductDto> AddProduct(ProductDto product);
    }
}
