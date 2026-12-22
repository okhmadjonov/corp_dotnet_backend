using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class Product : DefaultTable
    {
        public string Slug { get; set; } = string.Empty;
        public decimal Price { get; set; }                 // 0 = tekin
        public string? SizeRange { get; set; }             // "42–52", "98–128 sm"
        public bool IsActive { get; set; } = true;
        public int ViewsCount { get; set; }

        public Guid AgeCategoryId { get; set; }
        public AgeCategory? AgeCategory { get; set; }

        public Guid ClothingTypeId { get; set; }
        public ClothingType? ClothingType { get; set; }

        public ICollection<ProductTranslate> Translations { get; set; } = new List<ProductTranslate>();
        public ICollection<Season> Seasons { get; set; } = new List<Season>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductFile> Files { get; set; } = new List<ProductFile>();
    }
}