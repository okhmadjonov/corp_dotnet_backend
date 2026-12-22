using DS.Domain.Enums;

namespace DS.Application.Operations.Products.Common
{
    public class AdminProductVm
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public Dictionary<string, string> Name { get; set; } = new();
        public Dictionary<string, string> Description { get; set; } = new();
        public decimal Price { get; set; }
        public bool IsFree => Price == 0;
        public string? SizeRange { get; set; }
        public bool IsActive { get; set; }
        public int ViewsCount { get; set; }
        public Guid GenderId { get; set; }
        public Guid AgeCategoryId { get; set; }
        public Guid ClothingTypeId { get; set; }
        public List<Guid> SeasonIds { get; set; } = new();
        public List<ProductImageVm> Images { get; set; } = new();
        public List<ProductFileVm> Files { get; set; } = new();
        public List<string> MissingLanguages { get; set; } = new();
        public int PurchasesCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public record ProductImageVm(Guid Id, string? Url, string? ThumbnailUrl, bool IsMain, int SortOrder);

    public record ProductFileVm(Guid Id, string OriginalName, ProductFileType FileType, string ContentType, long SizeBytes, int SortOrder, DateTime CreatedAt);

    public class AdminProductListItemVm
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsFree => Price == 0;
        public string? SizeRange { get; set; }
        public bool IsActive { get; set; }
        public int ViewsCount { get; set; }
        public Guid GenderId { get; set; }
        public Guid AgeCategoryId { get; set; }
        public Guid ClothingTypeId { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string AgeCategory { get; set; } = string.Empty;
        public string ClothingType { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public int ImagesCount { get; set; }
        public int FilesCount { get; set; }
        public int PurchasesCount { get; set; }
        public List<string> MissingLanguages { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>Yuklab olinadigan fayl (oqim controller'da yopiladi)</summary>
    public record FileDownloadVm(Stream Content, string ContentType, string FileName);
}
