using DS.Application.Interfaces;
using MediatR;

namespace DS.Application.Operations.Auth.Commands.ChangePassword
{
    public class ChangePasswordCommand : IRequest<Unit>, ISensitiveRequest
    {
        public Guid UserId { get; set; }
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        /// <summary>Joriy qurilma sessiyasi yopilmasin (cookie'dagi refresh token)</summary>
        public string? CurrentRefreshToken { get; set; }
    }
}
