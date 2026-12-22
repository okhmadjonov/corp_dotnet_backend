using DS.Application.Common.Models;
using DS.Application.Operations.Admin.Purchases;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: xaridlar (kimda qaysi lekalo bor) va qo'lda ruxsat berish</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/purchases")]
    public class AdminPurchasesController : BaseController
    {
        /// <summary>Ro'yxat: foydalanuvchi, lekalo, manba bo'yicha</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AdminPurchaseVm>>> List([FromQuery] GetAdminPurchasesQuery query) => Ok(await Mediator.Send(query));

        /// <summary>Ruxsat berish: <c>{ userId, productId }</c></summary>
        [HttpPost]
        public async Task<ActionResult<AdminPurchaseVm>> Grant([FromBody] GrantPurchaseDto dto) =>
            StatusCode(StatusCodes.Status201Created, await Mediator.Send(new GrantPurchaseCommand(dto.UserId, dto.ProductId)));

        /// <summary>Admin bergan ruxsatni bekor qilish (boshqa manbalar — 409)</summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Revoke(Guid id)
        {
            await Mediator.Send(new RevokePurchaseCommand(id));
            return NoContent();
        }
    }
}
