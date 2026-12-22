using DS.Application.Interfaces;
using MediatR;

namespace DS.Application.Operations.Auth.Commands.Logout
{
    public class LogoutCommand : IRequest<Unit>, ISensitiveRequest
    {
        public string? RefreshToken { get; set; }
    }
}
