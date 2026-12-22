using DS.Application.Operations.AgeCategories.Common;
using MediatR;

namespace DS.Application.Operations.AgeCategories.Queries.GetAdminAgeCategories
{
    /// <summary>Admin: barcha yosh kategoriyalari (nofaollari ham), 4 tilda, mahsulotlar soni bilan</summary>
    public record GetAdminAgeCategoriesQuery(Guid? GenderId = null, Guid? Id = null) : IRequest<List<AdminAgeCategoryVm>>;
}
