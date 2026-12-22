using DS.Application.Operations.ClothingTypes.Commands.DeleteClothingType;
using DS.Application.Operations.ClothingTypes.Commands.SaveClothingType;
using DS.Application.Operations.ClothingTypes.Common;
using DS.Application.Operations.ClothingTypes.Queries.GetAdminClothingTypes;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: kiyim turlari (ko'ylak, shim, ...)</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/clothing-types")]
    public class AdminClothingTypesController : BaseController
    {
        /// <summary>Ro'yxat (nofaollari ham), mahsulotlar soni bilan</summary>
        [HttpGet]
        public async Task<ActionResult<List<AdminClothingTypeVm>>> List() =>
            Ok(await Mediator.Send(new GetAdminClothingTypesQuery()));

        /// <summary>Bittasi</summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AdminClothingTypeVm>> Get(Guid id)
        {
            var item = (await Mediator.Send(new GetAdminClothingTypesQuery(id))).SingleOrDefault();
            return item == null ? throw new Application.Common.Exceptions.NotFoundException("Kiyim turi", id) : Ok(item);
        }

        /// <summary>Yaratish. slug bo'sh bo'lsa inglizcha (yo'q bo'lsa o'zbekcha) nomdan yasaladi.</summary>
        [HttpPost]
        public async Task<ActionResult<AdminClothingTypeVm>> Create([FromBody] SaveClothingTypeDto dto)
        {
            var item = await Mediator.Send(dto.ToCommand());
            return CreatedAtAction(nameof(Get), new { id = item.Id, version = "1" }, item);
        }

        /// <summary>Tahrirlash</summary>
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<AdminClothingTypeVm>> Update(Guid id, [FromBody] SaveClothingTypeDto dto) =>
            Ok(await Mediator.Send(dto.ToCommand(id)));

        /// <summary>O'chirish. Lekalolar bog'langan bo'lsa 409.</summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await Mediator.Send(new DeleteClothingTypeCommand(id));
            return NoContent();
        }
    }
}
