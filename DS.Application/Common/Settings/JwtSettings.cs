namespace DS.Application.Common.Settings
{
    public class JwtSettings
    {
        public const string Section = "JwtSettings";

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public int TokenValidityInMinutes { get; set; } = 15;
        public int RefreshTokenValidityInDays { get; set; } = 7;
    }
}
