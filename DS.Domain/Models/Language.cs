using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class Language : EmptyTable
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}