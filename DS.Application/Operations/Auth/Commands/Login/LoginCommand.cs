using DS.Application.Interfaces;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Enums;
using MediatR;

namespace DS.Application.Operations.Auth.Commands.Login
{
    public class LoginCommand : IRequest<AuthResultVm>, ISensitiveRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public ClientApp App { get; set; } = ClientApp.Site;
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
    }
}
