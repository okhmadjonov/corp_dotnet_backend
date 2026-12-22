using DS.Application.Operations.Auth.Commands.ChangePassword;
using DS.Application.Operations.Auth.Commands.Login;
using DS.Application.Operations.Auth.Commands.Logout;
using DS.Application.Operations.Auth.Commands.RefreshToken;
using DS.Application.Operations.Auth.Commands.Register;
using DS.Application.Operations.Auth.Commands.UpdateProfile;
using DS.Application.Operations.Auth.Common;
using DS.Application.Operations.Auth.Queries.GetMe;
using DS.WebApi.Controllers.Base;
using DS.WebApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DS.WebApi.Controllers
{
    /// <summary>
    /// Kirish va sessiya. Access token javobda (front xotirada saqlaydi, 15 daqiqa),
    /// refresh token httpOnly cookie'da. Admin panel har so'rovda <c>X-App: admin</c> yuboradi.
    /// </summary>
    public class AuthController : BaseController
    {
        private readonly RefreshCookie _cookie;

        public AuthController(RefreshCookie cookie) => _cookie = cookie;

        /// <summary>Saytda ro'yxatdan o'tish (telefon + parol). Darhol tizimga kiritadi.</summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResultVm>> Register([FromBody] RegisterDto dto)
        {
            var result = await Mediator.Send(dto.ToCommand(ClientIp, ClientUserAgent));
            _cookie.Write(Response, Domain.Enums.ClientApp.Site, result.RefreshToken, result.RefreshTokenExpiresAt);
            return Ok(result);
        }

        /// <summary>Kirish. Admin panel uchun X-App: admin (faqat SuperAdmin va Operator).</summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResultVm>> Login([FromBody] LoginDto dto)
        {
            var app = ClientApp;
            var result = await Mediator.Send(dto.ToCommand(app, ClientIp, ClientUserAgent));
            _cookie.Write(Response, app, result.RefreshToken, result.RefreshTokenExpiresAt);
            return Ok(result);
        }

        /// <summary>Yangi access token (cookie'dagi refresh token bilan, rotation).</summary>
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResultVm>> Refresh()
        {
            var app = ClientApp;
            try
            {
                var result = await Mediator.Send(new RefreshTokenCommand
                {
                    RefreshToken = _cookie.Read(Request, app) ?? string.Empty,
                    App = app,
                    Ip = ClientIp,
                    UserAgent = ClientUserAgent,
                });
                _cookie.Write(Response, app, result.RefreshToken, result.RefreshTokenExpiresAt);
                return Ok(result);
            }
            catch
            {
                _cookie.Delete(Response, app);
                throw;
            }
        }

        /// <summary>Chiqish: joriy sessiya yopiladi, cookie o'chiriladi.</summary>
        [HttpPost("logout")]
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            var app = ClientApp;
            await Mediator.Send(new LogoutCommand { RefreshToken = _cookie.Read(Request, app) });
            _cookie.Delete(Response, app);
            return NoContent();
        }

        /// <summary>Joriy foydalanuvchi</summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<CurrentUserVm>> Me() =>
            Ok(await Mediator.Send(new GetMeQuery(UserId)));

        /// <summary>Profilni tahrirlash (ism, til)</summary>
        [HttpPut("me")]
        [Authorize]
        public async Task<ActionResult<CurrentUserVm>> UpdateMe([FromBody] UpdateProfileDto dto) =>
            Ok(await Mediator.Send(dto.ToCommand(UserId)));

        /// <summary>Parolni almashtirish: boshqa qurilmalardagi sessiyalar yopiladi</summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            await Mediator.Send(dto.ToCommand(UserId, _cookie.Read(Request, ClientApp)));
            return NoContent();
        }
    }
}
