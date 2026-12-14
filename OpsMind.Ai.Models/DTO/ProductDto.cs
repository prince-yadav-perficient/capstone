namespace OpsMind.Ai.Models.DTO
{
    public class ProductDto
    {
        public int? id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
