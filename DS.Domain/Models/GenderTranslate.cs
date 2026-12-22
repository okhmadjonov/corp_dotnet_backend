using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class GenderTranslate : TranslationTable
    {
        public Guid GenderId { get; set; }
        public Gender? Gender { get; set; }
    }
}