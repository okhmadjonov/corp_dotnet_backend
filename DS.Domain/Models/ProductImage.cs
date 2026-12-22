using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class ProductImage : EmptyTable
    {
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public string Path { get; set; } = string.Empty;           // products/{id}/abc.webp
        public string? ThumbnailPath { get; set; }                  // products/{id}/abc_thumb.webp
        public bool IsMain { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}