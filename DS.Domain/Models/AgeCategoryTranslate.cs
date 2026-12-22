using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class AgeCategoryTranslate : TranslationTable
    {
        public Guid AgeCategoryId { get; set; }
        public AgeCategory? AgeCategory { get; set; }
    }
}