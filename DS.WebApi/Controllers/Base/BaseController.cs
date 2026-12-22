using Asp.Versioning;
using DS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DS.WebApi.Controllers.Base
{
    [ApiController]
    [ApiVersion("1.0")]
    [Produces("application/json")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

        internal Guid UserId => User.Identity?.IsAuthenticated != true
            ? Guid.Empty
            : Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        protected string? ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString();
        protected string? ClientUserAgent => Request.Headers.UserAgent.ToString();

        /// <summary>X-App: admin | site (yo'q bo'lsa site). Admin va sayt sessiyalari alohida.</summary>
        protected ClientApp ClientApp =>
            string.Equals(Request.Headers["X-App"].ToString(), "admin", StringComparison.OrdinalIgnoreCase)
                ? ClientApp.Admin
                : ClientApp.Site;
    }
}
