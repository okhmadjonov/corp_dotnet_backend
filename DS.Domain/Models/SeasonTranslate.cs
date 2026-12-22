using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class SeasonTranslate : TranslationTable
    {
        public Guid SeasonId { get; set; }
        public Season? Season { get; set; }
    }
}