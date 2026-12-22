using DS.Application.Interfaces;
using DS.Domain.Constants;

namespace DS.WebApi.Services
{
    /// <summary>
    /// Accept-Language dan til: "ru-RU,ru;q=0.9" -> ru, "uz-Cyrl" -> uz-Cyrl, "uz-Latn"/"uz" -> uz.
    /// Topilmasa — uz.
    /// </summary>
    public class CurrentLanguage : ICurrentLanguage
    {
        private readonly IHttpContextAccessor _accessor;

        public CurrentLanguage(IHttpContextAccessor accessor) => _accessor = accessor;

        public string Code => Resolve(_accessor.HttpContext?.Request.Headers.AcceptLanguage.ToString());

        public static string Resolve(string? header)
        {
            if (string.IsNullOrWhiteSpace(header))
                return LanguageCodes.Default;

            var candidates = header.Split(',')
                .Select(part => part.Split(';'))
                .Select(p => new
                {
                    Tag = p[0].Trim(),
                    Q = p.Length > 1 && p[1].Trim().StartsWith("q=") && double.TryParse(p[1].Trim()[2..],
                        System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var q) ? q : 1.0,
                })
                .OrderByDescending(x => x.Q);

            foreach (var c in candidates)
            {
                var tag = c.Tag.ToLowerInvariant();
                if (tag.StartsWith("uz-cyrl")) return LanguageCodes.UzCyrl;
                if (tag == "uz" || tag.StartsWith("uz-")) return LanguageCodes.Uz;
                if (tag == "ru" || tag.StartsWith("ru-")) return LanguageCodes.Ru;
                if (tag == "en" || tag.StartsWith("en-")) return LanguageCodes.En;
            }
            return LanguageCodes.Default;
        }
    }
}
