using DS.Application.Common.Exceptions;
using DS.Application.Common.Utilities;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Constants;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace DS.Application.Operations.Auth.Commands.Register
{
    /// <summary>Saytda ro'yxatdan o'tish (Customer). SMS tasdiqlash keyinroq.</summary>
    public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResultVm>
    {
        private readonly UserManager<User> _userManager;
        private readonly AuthSessionService _sessions;

        public RegisterHandler(UserManager<User> userManager, AuthSessionService sessions)
        {
            _userManager = userManager;
            _sessions = sessions;
        }

        public async Task<AuthResultVm> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var phone = PhoneNumber.Normalize(request.PhoneNumber);
            if (await _userManager.FindByNameAsync(phone) != null)
                throw new ConflictException("Bu telefon raqam bilan akkaunt bor. Kirish sahifasidan foydalaning");

            var user = new User
            {
                UserName = phone,
                PhoneNumber = phone,
                FullName = request.FullName.Trim(),
                PreferredLanguage = request.PreferredLanguage,
                IsActive = true,
            };

            var created = await _userManager.CreateAsync(user, request.Password);
            if (!created.Succeeded)
                throw new BadRequestException(string.Join("; ", created.Errors.Select(e => e.Description)));
            await _userManager.AddToRoleAsync(user, Roles.Customer);

            return await _sessions.IssueAsync(user, ClientApp.Site, request.Ip, request.UserAgent, cancellationToken);
        }
    }
}
