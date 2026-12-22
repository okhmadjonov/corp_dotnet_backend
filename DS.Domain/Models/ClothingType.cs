using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class ClothingType : DefaultTable
    {
        public string Slug { get; set; } = string.Empty;   // koylak, shim, kurtka
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<ClothingTypeTranslate> Translations { get; set; } = new List<ClothingTypeTranslate>();
    }
}