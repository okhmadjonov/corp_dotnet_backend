using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Catalog.Queries.GetProduct
{
    /// <summary>Lekalo sahifasi. Har ochilishda ko'rishlar soni bittaga oshadi.</summary>
    public record GetProductQuery(string Slug) : IRequest<ProductDetailVm>;
}
