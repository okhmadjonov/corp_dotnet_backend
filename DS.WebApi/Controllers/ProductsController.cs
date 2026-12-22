using DS.Application.Common.Models;
using DS.Application.Operations.Catalog.Common;
using DS.Application.Operations.Catalog.Queries.GetHome;
using DS.Application.Operations.Catalog.Queries.GetProduct;
using DS.Application.Operations.Catalog.Queries.GetProducts;
using DS.Application.Operations.Catalog.Queries.GetSimilarProducts;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>
    /// Ochiq katalog. Token yuborilsa kartochkalarda isFavorite / inCart / isPurchased to'ldiriladi.
    /// Nomlar Accept-Language tilida.
    /// </summary>
    [AllowAnonymous]
    public class ProductsController : BaseController
    {
        /// <summary>Ro'yxat: filtrlar, qidiruv, saralash, sahifalash</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductCardVm>>> List([FromQuery] GetProductsQuery query) =>
            Ok(await Mediator.Send(query));

        /// <summary>Bosh sahifa bloklari: yangilar, mashhurlar, tekinlar</summary>
        [HttpGet("home")]
        public async Task<ActionResult<HomeVm>> Home([FromQuery] int limit = 8) =>
            Ok(await Mediator.Send(new GetHomeQuery(limit)));

        /// <summary>Lekalo sahifasi (slug bo'yicha). <c>view=false</c> — ko'rishlar soni oshmaydi (masalan, til almashganda).</summary>
        [HttpGet("{slug}")]
        public async Task<ActionResult<ProductDetailVm>> Get(string slug, [FromQuery] bool view = true) =>
            Ok(await Mediator.Send(new GetProductQuery(slug, view)));

        /// <summary>O'xshash lekalolar</summary>
        [HttpGet("{slug}/similar")]
        public async Task<ActionResult<List<ProductCardVm>>> Similar(string slug, [FromQuery] int limit = 8) =>
            Ok(await Mediator.Send(new GetSimilarProductsQuery(slug, limit)));
    }
}
