using DS.Application.Common.Models;
using DS.Application.Operations.Admin.Orders;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: buyurtmalar. To'lov tizimi ulanguncha to'lov qo'lda tasdiqlanadi.</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/orders")]
    public class AdminOrdersController : BaseController
    {
        /// <summary>Ro'yxat: holat, qidiruv (raqam / telefon / ism), sana oralig'i</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AdminOrderVm>>> List([FromQuery] GetAdminOrdersQuery query) => Ok(await Mediator.Send(query));

        /// <summary>Holatlar bo'yicha soni (tablar uchun)</summary>
        [HttpGet("counts")]
        public async Task<ActionResult<OrderCountsVm>> Counts() => Ok(await Mediator.Send(new GetOrderCountsQuery()));

        /// <summary>Bittasi</summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AdminOrderVm>> Get(Guid id) => Ok(await Mediator.Send(new GetAdminOrderQuery(id)));

        /// <summary>To'landi deb belgilash → xaridorga lekalolar ochiladi</summary>
        [HttpPost("{id:guid}/mark-paid")]
        public async Task<ActionResult<AdminOrderVm>> MarkPaid(Guid id) => Ok(await Mediator.Send(new MarkOrderPaidCommand(id)));

        /// <summary>Bekor qilish (faqat Pending)</summary>
        [HttpPost("{id:guid}/cancel")]
        public async Task<ActionResult<AdminOrderVm>> Cancel(Guid id) => Ok(await Mediator.Send(new AdminCancelOrderCommand(id)));
    }
}
