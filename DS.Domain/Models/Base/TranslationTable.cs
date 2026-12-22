namespace DS.Domain.Models.Base
{
    public abstract class TranslationTable : EmptyTable
    {
        public Guid LanguageId { get; set; }
        public Language? Language { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}