using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Catalog.Queries.GetSimilarProducts
{
    /// <summary>O'xshashlar: avval shu yosh + shu tur, keyin shu yosh yoki shu tur; ichida mashhurlari oldin</summary>
    public record GetSimilarProductsQuery(string Slug, int Limit = 8) : IRequest<List<ProductCardVm>>;
}
