using Pgvector;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpsMind.Ai.Infrastructure.Persistence.Entities
{
    [Table("products", Schema = "agent")]
    public class ProductDbo
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        [Column("category")]
        public string? Category { get; set; }
        [Column("price")]
        public decimal Price { get; set; }
        [Column("description")]
        public string? Description { get; set; }
        [Column("embedding", TypeName = "vector(1536)")]
        public Vector? Embedding { get; set; }
    }
}
