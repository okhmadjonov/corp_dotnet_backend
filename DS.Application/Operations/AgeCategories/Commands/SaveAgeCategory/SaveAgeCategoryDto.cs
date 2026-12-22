namespace DS.Application.Operations.AgeCategories.Commands.SaveAgeCategory
{
    public class SaveAgeCategoryDto
    {
        public Guid GenderId { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public int? MinAgeMonths { get; set; }
        public int? MaxAgeMonths { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public SaveAgeCategoryCommand ToCommand(Guid? id = null) => new()
        {
            Id = id,
            GenderId = GenderId,
            Name = Name,
            MinAgeMonths = MinAgeMonths,
            MaxAgeMonths = MaxAgeMonths,
            SortOrder = SortOrder,
            IsActive = IsActive,
        };
    }
}
