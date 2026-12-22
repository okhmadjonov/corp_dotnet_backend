using DS.Application.Interfaces;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Enums;
using MediatR;

namespace DS.Application.Operations.Auth.Commands.RefreshToken
{
    /// <summary>Refresh token httpOnly cookie'dan keladi (controller o'qiydi)</summary>
    public class RefreshTokenCommand : IRequest<AuthResultVm>, ISensitiveRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        public ClientApp App { get; set; } = ClientApp.Site;
        public string? Ip { get; set; }
        public string? UserAgent { get; set; }
    }
}
