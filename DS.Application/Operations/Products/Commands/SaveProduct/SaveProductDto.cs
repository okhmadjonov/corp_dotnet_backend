namespace DS.Application.Operations.Products.Commands.SaveProduct
{
    public class SaveProductDto
    {
        /// <summary>Bo'sh bo'lsa nomdan yasaladi</summary>
        public string? Slug { get; set; }
        /// <summary>{ "uz": "...", "uz-Cyrl": "...", "ru": "...", "en": "..." } — uz majburiy</summary>
        public Dictionary<string, string> Name { get; set; } = new();
        public Dictionary<string, string>? Description { get; set; }
        /// <summary>so'mda; 0 — tekin</summary>
        public decimal Price { get; set; }
        /// <summary>"42–52", "98–128 sm"</summary>
        public string? SizeRange { get; set; }
        public Guid AgeCategoryId { get; set; }
        public Guid ClothingTypeId { get; set; }
        public List<Guid> SeasonIds { get; set; } = new();
        public bool IsActive { get; set; } = true;

        public SaveProductCommand ToCommand(Guid? id = null) => new()
        {
            Id = id,
            Slug = Slug,
            Name = Name,
            Description = Description,
            Price = Price,
            SizeRange = SizeRange,
            AgeCategoryId = AgeCategoryId,
            ClothingTypeId = ClothingTypeId,
            SeasonIds = SeasonIds ?? new(),
            IsActive = IsActive,
        };
    }
}
