using DS.Application.Common.Localization;
using DS.Domain.Enums;

namespace DS.Application.Operations.Catalog.Common
{
    /// <summary>Katalog kartochkasi. isFavorite / inCart / isPurchased — faqat kirgan foydalanuvchi uchun (aks holda false).</summary>
    public class ProductCardVm
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsFree => Price == 0;
        public string? SizeRange { get; set; }
        public string? ImageUrl { get; set; }
        public string? ThumbnailUrl { get; set; }
        public GenderRef? Gender { get; set; }
        public AgeCategoryRef? AgeCategory { get; set; }
        public ClothingTypeRef? ClothingType { get; set; }
        public List<SeasonRef> Seasons { get; set; } = new();
        public int ViewsCount { get; set; }
        /// <summary>Oxirgi 14 kunda qo'shilgan</summary>
        public bool IsNew { get; set; }
        public bool IsFavorite { get; set; }
        public bool InCart { get; set; }
        public bool IsPurchased { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ProductDetailVm : ProductCardVm
    {
        public string Description { get; set; } = string.Empty;
        public List<CatalogImageVm> Images { get; set; } = new();
        /// <summary>Lekalo fayllari ro'yxati (yuklab olish — faqat xarid qilinganda: GET /downloads/{id})</summary>
        public List<CatalogFileVm> Files { get; set; } = new();
    }

    public record CatalogImageVm(string? Url, string? ThumbnailUrl, bool IsMain);

    public record CatalogFileVm(Guid Id, string OriginalName, ProductFileType FileType, long SizeBytes);

    public class HomeVm
    {
        public List<ProductCardVm> Newest { get; set; } = new();
        public List<ProductCardVm> Popular { get; set; } = new();
        public List<ProductCardVm> Free { get; set; } = new();
    }
}
