using DS.Application.Common.Models;
using DS.Application.Operations.Products.Common;
using MediatR;

namespace DS.Application.Operations.Products.Queries.GetAdminProducts
{
    public class GetAdminProductsQuery : PageQuery, IRequest<PagedResult<AdminProductListItemVm>>
    {
        /// <summary>Nom (istalgan tilda) yoki slug bo'yicha</summary>
        public string? Search { get; set; }
        public Guid? GenderId { get; set; }
        public Guid? AgeCategoryId { get; set; }
        public Guid? ClothingTypeId { get; set; }
        public Guid? SeasonId { get; set; }
        public bool? IsActive { get; set; }
        /// <summary>free | paid</summary>
        public string? Price { get; set; }
        /// <summary>Faqat shu tilda nomi yo'qlari (uz | uz-Cyrl | ru | en)</summary>
        public string? MissingLanguage { get; set; }
        /// <summary>new (standart) | old | popular | cheap | expensive | name</summary>
        public string? Sort { get; set; }
    }
}
