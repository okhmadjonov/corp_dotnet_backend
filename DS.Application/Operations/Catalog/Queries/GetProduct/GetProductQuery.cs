using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Catalog.Queries.GetProduct
{
    /// <summary>Lekalo sahifasi. CountView = true bo'lsa ko'rishlar soni bittaga oshadi.</summary>
    public record GetProductQuery(string Slug, bool CountView = true) : IRequest<ProductDetailVm>;
}
