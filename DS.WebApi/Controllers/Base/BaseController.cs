using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DS.WebApi.Controllers.Base
{
    [ApiVersion("1.0")]
    [Produces("application/json")]
    [Route("api/{version:apiVersion}/[controller]")]
    public abstract class BaseController : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

        internal Guid UserId => User.Identity?.IsAuthenticated != true
            ? Guid.Empty
            : Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}
