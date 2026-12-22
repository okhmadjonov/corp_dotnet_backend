using DS.Application.Interfaces;
using DS.Application.Operations.Auth.Common;
using MediatR;

namespace DS.Application.Operations.Auth.Commands.Register
{
    public class RegisterCommand : IRequest<AuthResultVm>, ISensitiveRequest
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PreferredLanguage { get; set; }
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
    }
}
