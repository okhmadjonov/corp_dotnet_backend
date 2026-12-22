using DS.Domain.Enums;
using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class ProductFile : EmptyTable
    {
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public string StoredName { get; set; } = string.Empty;     // diskdagi nom: {guid}.pdf
        public string OriginalName { get; set; } = string.Empty;   // yuklab olishda beriladigan nom
        public ProductFileType FileType { get; set; }
        public string ContentType { get; set; } = string.Empty;    // application/pdf, image/png
        public long SizeBytes { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}