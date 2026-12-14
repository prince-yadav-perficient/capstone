using Microsoft.EntityFrameworkCore;
using OpsMind.Ai.Application.Contracts;
using OpsMind.Ai.Infrastructure.Persistence.Contexts;
using OpsMind.Ai.Infrastructure.Persistence.Entities;
using OpsMind.Ai.Models.DTO;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace OpsMind.Ai.Infrastructure.Persistence;

public sealed class ProductRepository(PgContext context) : IProductRepository
{
    public async Task<IReadOnlyList<ProductDto>> SearchAsync(float[] embedding)
    {
        var vector = new Vector(embedding);
        var matches = await context.products
            .OrderBy(product => product.Embedding!.CosineDistance(vector))
            .Take(2)
            .Select(product => new ProductDto
            {
                id = product.Id,
                Name = product.Name,
                Category = product.Category,
                Price = product.Price,
                Description = product.Description ?? string.Empty
            })
            .ToListAsync();

        return matches;
    }

    public async Task<ProductDto> AddAsync(ProductDto product, float[] embedding)
    {
        var entity = new ProductDbo
        {
            Name = product.Name,
            Category = product.Category,
            Price = product.Price,
            Description = product.Description,
            Embedding = new Vector(embedding)
        };

        await context.products.AddAsync(entity);
        await context.SaveChangesAsync();

        return new ProductDto
        {
            id = entity.Id,
            Name = entity.Name,
            Category = entity.Category,
            Price = entity.Price,
            Description = entity.Description ?? string.Empty
        };
    }
}
