using DS.Application.Common.Settings;
using DS.Domain.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DS.Application.Common.Utilities
{
    /// <summary>
    /// Access token (JWT, qisqa muddatli, javobda) va refresh token (tasodifiy satr, httpOnly cookie'da;
    /// bazada faqat SHA-256 hash saqlanadi).
    /// </summary>
    public class TokenManager
    {
        public const string FullNameClaim = "full_name";

        private readonly JwtSettings _settings;

        public TokenManager(IOptions<JwtSettings> settings) => _settings = settings.Value;

        public TimeSpan RefreshTokenLifetime => TimeSpan.FromDays(_settings.RefreshTokenValidityInDays);

        public (string Token, DateTime ExpiresAt) CreateAccessToken(User user, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName ?? string.Empty),
                new(FullNameClaim, user.FullName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var expiresAt = DateTime.UtcNow.AddMinutes(_settings.TokenValidityInMinutes);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        /// <summary>64 bayt tasodifiy, URL-xavfsiz base64</summary>
        public static string GenerateRefreshToken() =>
            Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

        public static string Hash(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
