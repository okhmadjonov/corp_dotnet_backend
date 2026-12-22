using DS.Application.Common.Models;
using DS.Application.Operations.Orders;
using DS.Application.Operations.Orders.Common;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>Mening buyurtmalarim</summary>
    [Authorize]
    public class OrdersController : BaseController
    {
        /// <summary>Savatchadan buyurtma yaratish (Pending). Savatcha tozalanadi.</summary>
        [HttpPost("checkout")]
        public async Task<ActionResult<OrderVm>> Checkout()
        {
            var order = await Mediator.Send(new CheckoutCommand());
            return CreatedAtAction(nameof(Get), new { id = order.Id, version = "1" }, order);
        }

        /// <summary>Ro'yxat (yangisi birinchi)</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<OrderVm>>> List([FromQuery] GetMyOrdersQuery query) => Ok(await Mediator.Send(query));

        /// <summary>Bittasi</summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderVm>> Get(Guid id) => Ok(await Mediator.Send(new GetMyOrderQuery(id)));

        /// <summary>Bekor qilish (faqat Pending)</summary>
        [HttpPost("{id:guid}/cancel")]
        public async Task<ActionResult<OrderVm>> Cancel(Guid id) => Ok(await Mediator.Send(new CancelMyOrderCommand(id)));
    }
}
