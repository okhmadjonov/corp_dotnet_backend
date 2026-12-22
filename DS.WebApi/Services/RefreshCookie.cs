using DS.Domain.Enums;

namespace DS.WebApi.Services
{
    /// <summary>
    /// Refresh token faqat httpOnly cookie'da (JS o'qiy olmaydi). Admin va sayt uchun alohida nom —
    /// bitta brauzerda ikkalasiga kirib turish mumkin.
    /// SameSite: localhost:8000 → localhost:8001 bir "site" hisoblanadi, Lax yetarli.
    /// Frontlar boshqa domenda bo'lsa: "RefreshCookie:SameSite": "None" (HTTPS shart).
    /// </summary>
    public class RefreshCookie
    {
        public const string Path = "/api/v1/auth";

        private readonly SameSiteMode _sameSite;

        public RefreshCookie(IConfiguration configuration)
        {
            _sameSite = Enum.TryParse<SameSiteMode>(configuration["RefreshCookie:SameSite"], true, out var mode)
                ? mode
                : SameSiteMode.Lax;
        }

        public static string Name(ClientApp app) => app == ClientApp.Admin ? "ds_rt_admin" : "ds_rt_site";

        public string? Read(HttpRequest request, ClientApp app) => request.Cookies[Name(app)];

        public void Write(HttpResponse response, ClientApp app, string token, DateTime expiresAt) =>
            response.Cookies.Append(Name(app), token, Options(response.HttpContext.Request, expiresAt));

        public void Delete(HttpResponse response, ClientApp app) =>
            response.Cookies.Delete(Name(app), Options(response.HttpContext.Request, null));

        private CookieOptions Options(HttpRequest request, DateTime? expiresAt) => new()
        {
            HttpOnly = true,
            Secure = request.IsHttps || _sameSite == SameSiteMode.None,
            SameSite = _sameSite,
            Path = Path,
            Expires = expiresAt,
            IsEssential = true,
        };
    }
}
