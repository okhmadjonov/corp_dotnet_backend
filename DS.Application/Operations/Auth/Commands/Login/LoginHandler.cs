using DS.Application.Common.Exceptions;
using DS.Application.Common.Utilities;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Constants;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DS.Application.Operations.Auth.Commands.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, AuthResultVm>
    {
        private const string WrongCredentials = "Telefon raqam yoki parol noto'g'ri";

        private readonly UserManager<User> _userManager;
        private readonly AuthSessionService _sessions;

        public LoginHandler(UserManager<User> userManager, AuthSessionService sessions)
        {
            _userManager = userManager;
            _sessions = sessions;
        }

        public async Task<AuthResultVm> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(PhoneNumber.Normalize(request.PhoneNumber))
                ?? throw new CredentialException(WrongCredentials);

            if (await _userManager.IsLockedOutAsync(user))
                throw new CredentialException("Juda ko'p noto'g'ri urinish. 15 daqiqadan keyin qayta urining");

            if (!await _userManager.CheckPasswordAsync(user, request.Password))
            {
                await _userManager.AccessFailedAsync(user);   // 5 ta xatodan keyin 15 daqiqa blok
                throw new CredentialException(WrongCredentials);
            }
            await _userManager.ResetAccessFailedCountAsync(user);

            if (!user.IsActive)
                throw new ForbiddenException("Akkaunt bloklangan. Administrator bilan bog'laning");

            if (request.App == ClientApp.Admin)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Any(r => Roles.AdminRoles.Contains(r)))
                    throw new ForbiddenException("Sizda admin panelga kirish huquqi yo'q");
            }

            return await _sessions.IssueAsync(user, request.App, request.Ip, request.UserAgent, cancellationToken);
        }
    }
}
