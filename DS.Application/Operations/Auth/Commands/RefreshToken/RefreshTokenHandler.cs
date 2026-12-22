using DS.Application.Common.Exceptions;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Application.Operations.Auth.Common;
using DS.Domain.Constants;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace DS.Application.Operations.Auth.Commands.RefreshToken
{
    /// <summary>
    /// Rotation: har refresh'da eski token "almashtirilgan" deb belgilanadi va yangisi beriladi.
    /// Almashtirilgan token qayta kelsa — o'g'irlangan bo'lishi mumkin: foydalanuvchining barcha sessiyalari yopiladi.
    /// Istisno: bir necha soniya ichidagi takror (ikki tab bir vaqtda refresh qilganda) — bu xavfsiz poyga holati.
    /// </summary>
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthResultVm>
    {
        private const string SessionExpired = "Sessiya tugagan. Qaytadan kiring";
        private static readonly TimeSpan RaceGrace = TimeSpan.FromSeconds(15);

        private readonly IDSDbContext _db;
        private readonly UserManager<User> _userManager;
        private readonly AuthSessionService _sessions;

        public RefreshTokenHandler(IDSDbContext db, UserManager<User> userManager, AuthSessionService sessions)
        {
            _db = db;
            _userManager = userManager;
            _sessions = sessions;
        }

        public async Task<AuthResultVm> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                throw new CredentialException(SessionExpired);

            var hash = TokenManager.Hash(request.RefreshToken);
            var token = await _db.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == hash, cancellationToken);
            var now = DateTime.UtcNow;

            if (token == null || token.App != request.App || token.RevokedAt != null || token.ExpiresAt <= now)
                throw new CredentialException(SessionExpired);

            if (token.RotatedAt != null && now - token.RotatedAt > RaceGrace)
            {
                Log.Warning("Refresh token qayta ishlatildi (user {UserId}) — barcha sessiyalar yopildi", token.UserId);
                await _sessions.RevokeAllAsync(token.UserId, cancellationToken);
                throw new CredentialException(SessionExpired);
            }

            var user = await _userManager.FindByIdAsync(token.UserId.ToString());
            if (user == null || !user.IsActive)
            {
                token.RevokedAt = now;
                await _db.SaveChangesAsync(cancellationToken);
                throw new CredentialException(SessionExpired);
            }

            if (request.App == ClientApp.Admin)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Any(r => Roles.AdminRoles.Contains(r)))
                {
                    token.RevokedAt = now;
                    await _db.SaveChangesAsync(cancellationToken);
                    throw new ForbiddenException("Sizda admin panelga kirish huquqi yo'q");
                }
            }

            token.RotatedAt ??= now;
            return await _sessions.IssueAsync(user, request.App, request.Ip, request.UserAgent, cancellationToken);
        }
    }
}
