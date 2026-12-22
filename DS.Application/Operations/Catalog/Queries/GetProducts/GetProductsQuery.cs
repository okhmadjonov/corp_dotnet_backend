using DS.Application.Common.Models;
using DS.Application.Operations.Catalog.Common;
using MediatR;

namespace DS.Application.Operations.Catalog.Queries.GetProducts
{
    public class GetProductsQuery : PageQuery, IRequest<PagedResult<ProductCardVm>>
    {
        /// <summary>male | female | kids</summary>
        public string? Gender { get; set; }
        public Guid? AgeCategoryId { get; set; }
        /// <summary>winter | spring | summer | autumn (vergul bilan bir nechta: winter,autumn)</summary>
        public string? Season { get; set; }
        /// <summary>Kiyim turi slug'i (vergul bilan bir nechta)</summary>
        public string? Type { get; set; }
        /// <summary>free | paid</summary>
        public string? Price { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? Search { get; set; }
        /// <summary>new (standart) | popular | cheap | expensive</summary>
        public string? Sort { get; set; }
    }
}
