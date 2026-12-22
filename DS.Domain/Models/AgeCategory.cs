using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class AgeCategory : DefaultTable
    {
        public Guid GenderId { get; set; }
        public Gender? Gender { get; set; }

        public int? MinAgeMonths { get; set; }
        public int? MaxAgeMonths { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<AgeCategoryTranslate> Translations { get; set; } = new List<AgeCategoryTranslate>();
    }
}