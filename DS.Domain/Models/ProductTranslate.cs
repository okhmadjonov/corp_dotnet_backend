using DS.Domain.Models.Base;

namespace DS.Domain.Models
{
    public class ProductTranslate : TranslationTable
    {
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }

        public string? Description { get; set; }
    }
}