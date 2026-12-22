using DS.Application.Common.Exceptions;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Auth.Commands.ChangePassword
{
    /// <summary>Parol almashsa — boshqa qurilmalardagi sessiyalar yopiladi, joriysi qoladi</summary>
    public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, Unit>
    {
        private readonly UserManager<User> _userManager;
        private readonly AuthSessionService _sessions;
        private readonly IDSDbContext _db;

        public ChangePasswordHandler(UserManager<User> userManager, AuthSessionService sessions, IDSDbContext db)
        {
            _userManager = userManager;
            _sessions = sessions;
            _db = db;
        }

        public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString())
                ?? throw new NotFoundException("Foydalanuvchi", request.UserId);

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(e => e.Code == nameof(IdentityErrorDescriber.PasswordMismatch)))
                    throw new BadRequestException("Joriy parol noto'g'ri");
                throw new BadRequestException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            Guid? currentId = null;
            if (!string.IsNullOrWhiteSpace(request.CurrentRefreshToken))
            {
                var hash = TokenManager.Hash(request.CurrentRefreshToken);
                currentId = await _db.RefreshTokens.Where(x => x.TokenHash == hash).Select(x => (Guid?)x.Id).FirstOrDefaultAsync(cancellationToken);
            }
            await _sessions.RevokeAllAsync(user.Id, cancellationToken, currentId);
            return Unit.Value;
        }
    }
}
