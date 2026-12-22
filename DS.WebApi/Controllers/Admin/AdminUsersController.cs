using DS.Application.Common.Models;
using DS.Application.Operations.Admin.Users;
using DS.Domain.Constants;
using DS.WebApi.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers.Admin
{
    /// <summary>Admin: foydalanuvchilar. Ko'rish — SuperAdmin va Operator; o'zgartirish — faqat SuperAdmin.</summary>
    [Authorize(Policy = Policies.Admin)]
    [Route("api/v{version:apiVersion}/admin/users")]
    public class AdminUsersController : BaseController
    {
        /// <summary>Ro'yxat: qidiruv (telefon / ism), rol, holat</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<AdminUserVm>>> List([FromQuery] GetAdminUsersQuery query) => Ok(await Mediator.Send(query));

        /// <summary>Bittasi</summary>
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AdminUserVm>> Get(Guid id) => Ok(await Mediator.Send(new GetAdminUserQuery(id)));

        /// <summary>Yaratish: <c>{ phoneNumber, fullName, password, role }</c></summary>
        [HttpPost]
        [Authorize(Policy = Policies.SuperAdmin)]
        public async Task<ActionResult<AdminUserVm>> Create([FromBody] CreateUserCommand command)
        {
            var user = await Mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = user.Id, version = "1" }, user);
        }

        /// <summary>Tahrirlash: <c>{ fullName, role, isActive }</c>. Bloklansa barcha sessiyalari yopiladi.</summary>
        [HttpPut("{id:guid}")]
        [Authorize(Policy = Policies.SuperAdmin)]
        public async Task<ActionResult<AdminUserVm>> Update(Guid id, [FromBody] UpdateUserDto dto) => Ok(await Mediator.Send(dto.ToCommand(id)));

        /// <summary>Parolni tiklash: <c>{ newPassword }</c></summary>
        [HttpPost("{id:guid}/reset-password")]
        [Authorize(Policy = Policies.SuperAdmin)]
        public async Task<IActionResult> ResetPassword(Guid id, [FromBody] ResetUserPasswordDto dto)
        {
            await Mediator.Send(new ResetUserPasswordCommand { Id = id, NewPassword = dto.NewPassword });
            return NoContent();
        }
    }
}
