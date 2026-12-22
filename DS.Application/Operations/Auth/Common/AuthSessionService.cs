using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Domain.Enums;
using DS.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Auth.Common
{
    /// <summary>Yangi sessiya: access token + bazaga yoziladigan refresh token</summary>
    public class AuthSessionService
    {
        private readonly IDSDbContext _db;
        private readonly UserManager<User> _userManager;
        private readonly TokenManager _tokens;

        public AuthSessionService(IDSDbContext db, UserManager<User> userManager, TokenManager tokens)
        {
            _db = db;
            _userManager = userManager;
            _tokens = tokens;
        }

        public async Task<AuthResultVm> IssueAsync(User user, ClientApp app, string? ip, string? userAgent, CancellationToken ct)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var (accessToken, accessExpires) = _tokens.CreateAccessToken(user, roles);

            var raw = TokenManager.GenerateRefreshToken();
            var refreshExpires = DateTime.UtcNow.Add(_tokens.RefreshTokenLifetime);
            _db.RefreshTokens.Add(new RefreshToken
            {
                UserId = user.Id,
                TokenHash = TokenManager.Hash(raw),
                App = app,
                ExpiresAt = refreshExpires,
                Ip = Truncate(ip, 45),
                UserAgent = Truncate(userAgent, 500),
            });
            await _db.SaveChangesAsync(ct);

            return new AuthResultVm
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessExpires,
                User = CurrentUserVm.From(user, roles),
                RefreshToken = raw,
                RefreshTokenExpiresAt = refreshExpires,
            };
        }

        /// <summary>Foydalanuvchining barcha faol sessiyalarini yopish (bloklash, parol almashishi, token o'g'irligi)</summary>
        public async Task RevokeAllAsync(Guid userId, CancellationToken ct, Guid? exceptTokenId = null)
        {
            var now = DateTime.UtcNow;
            await _db.RefreshTokens
                .Where(x => x.UserId == userId && x.RevokedAt == null && x.RotatedAt == null && x.Id != exceptTokenId)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now), ct);
        }

        private static string? Truncate(string? value, int max) =>
            value == null ? null : value.Length <= max ? value : value[..max];
    }
}
