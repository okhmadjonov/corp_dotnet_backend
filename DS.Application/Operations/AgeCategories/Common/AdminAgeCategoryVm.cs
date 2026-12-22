namespace DS.Application.Operations.AgeCategories.Common
{
    public class AdminAgeCategoryVm
    {
        public Guid Id { get; set; }
        public Guid GenderId { get; set; }
        public Dictionary<string, string> Name { get; set; } = new();
        public int? MinAgeMonths { get; set; }
        public int? MaxAgeMonths { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public int ProductsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
