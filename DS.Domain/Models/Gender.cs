using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class Gender : EmptyTable
    {
        public string Key { get; set; } = string.Empty;   // male | female | kids
        public int SortOrder { get; set; }

        public ICollection<GenderTranslate> Translations { get; set; } = new List<GenderTranslate>();
        public ICollection<AgeCategory> AgeCategories { get; set; } = new List<AgeCategory>();
    }
}