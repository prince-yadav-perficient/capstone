using OpsMind.Ai.Models.DTO;

namespace OpsMind.Ai.Application.Contracts;

public interface IProductRepository
{
    Task<IReadOnlyList<ProductDto>> SearchAsync(float[] embedding);
    Task<ProductDto> AddAsync(ProductDto product, float[] embedding);
}
