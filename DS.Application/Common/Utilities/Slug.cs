using System.Text;
using System.Text.RegularExpressions;

namespace DS.Application.Common.Utilities
{
    /// <summary>Lotin (o'zbek) nomdan URL slug: "Ko'k abaya" -> "kok-abaya"</summary>
    public static partial class Slug
    {
        public static string From(string? text)
        {
            var s = (text ?? string.Empty).ToLowerInvariant();
            s = s.Replace("o'", "o").Replace("g'", "g").Replace("ʻ", "").Replace("ʼ", "").Replace("'", "").Replace("`", "");
            var sb = new StringBuilder();
            foreach (var ch in s)
                sb.Append(ch is >= 'a' and <= 'z' or >= '0' and <= '9' ? ch : '-');
            var result = MultiDash().Replace(sb.ToString(), "-").Trim('-');
            return result.Length > 80 ? result[..80].Trim('-') : result;
        }

        public static bool IsValid(string? slug) => !string.IsNullOrEmpty(slug) && SlugRegex().IsMatch(slug);

        [GeneratedRegex("-{2,}")]
        private static partial Regex MultiDash();

        [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
        private static partial Regex SlugRegex();
    }
}
