using DS.Application.Operations.Auth.Common;
using MediatR;

namespace DS.Application.Operations.Auth.Commands.UpdateProfile
{
    public class UpdateProfileCommand : IRequest<CurrentUserVm>
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? PreferredLanguage { get; set; }
    }
}
