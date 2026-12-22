using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class ClothingTypeTranslate : TranslationTable
    {
        public Guid ClothingTypeId { get; set; }
        public ClothingType? ClothingType { get; set; }
    }
}