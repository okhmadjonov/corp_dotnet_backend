using DS.Application.Operations.Lookups.Queries.GetGenders;
using MediatR;

namespace DS.Application.Operations.Lookups.Queries.GetAgeCategories
{
    /// <summary>Faol yosh kategoriyalari (ixtiyoriy: jins bo'yicha)</summary>
    public record GetAgeCategoriesQuery(Guid? GenderId) : IRequest<List<AgeCategoryVm>>;
}
