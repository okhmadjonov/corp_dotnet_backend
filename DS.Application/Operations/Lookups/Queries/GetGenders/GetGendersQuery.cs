using MediatR;

namespace DS.Application.Operations.Lookups.Queries.GetGenders
{
    /// <summary>Katalog menyusi: jins → uning faol yosh kategoriyalari</summary>
    public record GetGendersQuery : IRequest<List<GenderVm>>;

    public class GenderVm
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<AgeCategoryVm> AgeCategories { get; set; } = new();
    }

    public class AgeCategoryVm
    {
        public Guid Id { get; set; }
        public Guid GenderId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? MinAgeMonths { get; set; }
        public int? MaxAgeMonths { get; set; }
    }
}
