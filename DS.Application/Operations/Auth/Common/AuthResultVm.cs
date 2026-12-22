using System.Text.Json.Serialization;

namespace DS.Application.Operations.Auth.Common
{
    /// <summary>
    /// Login/register/refresh javobi. Refresh token JSON'ga chiqmaydi — controller uni httpOnly cookie'ga yozadi.
    /// </summary>
    public class AuthResultVm
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAt { get; set; }
        public CurrentUserVm User { get; set; } = new();

        [JsonIgnore] public string RefreshToken { get; set; } = string.Empty;
        [JsonIgnore] public DateTime RefreshTokenExpiresAt { get; set; }
    }
}
