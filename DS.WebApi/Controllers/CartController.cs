using DS.Application.Operations.Cart;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>Savatcha (kirgan foydalanuvchi). Har amal yangilangan savatchani qaytaradi.</summary>
    [Authorize]
    public class CartController : BaseController
    {
        /// <summary>Savatcha: { items, count, total }</summary>
        [HttpGet]
        public async Task<ActionResult<CartVm>> Get() => Ok(await Mediator.Send(new GetCartQuery()));

        /// <summary>Qo'shish (faqat pullik, hali olinmagan lekalo)</summary>
        [HttpPost("{productId:guid}")]
        public async Task<ActionResult<CartVm>> Add(Guid productId) => Ok(await Mediator.Send(new AddToCartCommand(productId)));

        /// <summary>Olib tashlash</summary>
        [HttpDelete("{productId:guid}")]
        public async Task<ActionResult<CartVm>> Remove(Guid productId) => Ok(await Mediator.Send(new RemoveFromCartCommand(productId)));

        /// <summary>Tozalash</summary>
        [HttpDelete]
        public async Task<ActionResult<CartVm>> Clear() => Ok(await Mediator.Send(new ClearCartCommand()));
    }
}
