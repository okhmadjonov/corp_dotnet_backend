namespace DS.Application.Operations.ClothingTypes.Common
{
    public class AdminClothingTypeVm
    {
        public Guid Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public Dictionary<string, string> Name { get; set; } = new();
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public int ProductsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
