namespace DS.Application.Operations.ClothingTypes.Commands.SaveClothingType
{
    public class SaveClothingTypeDto
    {
        public string? Slug { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public SaveClothingTypeCommand ToCommand(Guid? id = null) => new()
        {
            Id = id,
            Slug = Slug,
            Name = Name,
            SortOrder = SortOrder,
            IsActive = IsActive,
        };
    }
}
