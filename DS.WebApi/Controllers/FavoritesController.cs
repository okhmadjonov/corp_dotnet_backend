using DS.Application.Operations.Catalog.Common;
using DS.Application.Operations.Favorites;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>Sevimlilar (kirgan foydalanuvchi)</summary>
    [Authorize]
    public class FavoritesController : BaseController
    {
        /// <summary>Ro'yxat</summary>
        [HttpGet]
        public async Task<ActionResult<List<ProductCardVm>>> List() => Ok(await Mediator.Send(new GetFavoritesQuery()));

        /// <summary>Qo'shish</summary>
        [HttpPost("{productId:guid}")]
        public async Task<IActionResult> Add(Guid productId)
        {
            await Mediator.Send(new AddFavoriteCommand(productId));
            return NoContent();
        }

        /// <summary>Olib tashlash</summary>
        [HttpDelete("{productId:guid}")]
        public async Task<IActionResult> Remove(Guid productId)
        {
            await Mediator.Send(new RemoveFavoriteCommand(productId));
            return NoContent();
        }
    }
}
