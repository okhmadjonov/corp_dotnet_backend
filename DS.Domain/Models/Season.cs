using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class Season : EmptyTable
    {
        public string Key { get; set; } = string.Empty;   // winter | spring | summer | autumn
        public int SortOrder { get; set; }

        public ICollection<SeasonTranslate> Translations { get; set; } = new List<SeasonTranslate>();
    }
}