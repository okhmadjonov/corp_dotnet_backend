using DS.Application.Operations.AgeCategories.Commands.DeleteAgeCategory;
using DS.Application.Operations.AgeCategories.Commands.SaveAgeCategory;
using DS.Application.Operations.AgeCategories.Common;
using DS.Application.Operations.AgeCategories.Queries.GetAdminAgeCategories;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: yosh kategoriyalari (jinsga bog'langan). Yosh oylarda.</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/age-categories")]
    public class AdminAgeCategoriesController : BaseController
    {
        /// <summary>Ro'yxat (nofaollari ham), mahsulotlar soni bilan</summary>
        [HttpGet]
        public async Task<ActionResult<List<AdminAgeCategoryVm>>> List([FromQuery] Guid? genderId) =>
            Ok(await Mediator.Send(new GetAdminAgeCategoriesQuery(genderId)));

        /// <summary>Bittasi</summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AdminAgeCategoryVm>> Get(Guid id)
        {
            var item = (await Mediator.Send(new GetAdminAgeCategoriesQuery(Id: id))).SingleOrDefault();
            return item == null ? throw new Application.Common.Exceptions.NotFoundException("Yosh kategoriyasi", id) : Ok(item);
        }

        /// <summary>Yaratish. name: { "uz": "...", "uz-Cyrl": "...", "ru": "...", "en": "..." } — uz majburiy.</summary>
        [HttpPost]
        public async Task<ActionResult<AdminAgeCategoryVm>> Create([FromBody] SaveAgeCategoryDto dto)
        {
            var item = await Mediator.Send(dto.ToCommand());
            return CreatedAtAction(nameof(Get), new { id = item.Id, version = "1" }, item);
        }

        /// <summary>Tahrirlash. Lekalolari bor kategoriyaning jinsini o'zgartirib bo'lmaydi (409).</summary>
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<AdminAgeCategoryVm>> Update(Guid id, [FromBody] SaveAgeCategoryDto dto) =>
            Ok(await Mediator.Send(dto.ToCommand(id)));

        /// <summary>O'chirish. Lekalolar bog'langan bo'lsa 409.</summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await Mediator.Send(new DeleteAgeCategoryCommand(id));
            return NoContent();
        }
    }
}
