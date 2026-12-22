using System.Text.RegularExpressions;

namespace DS.Application.Common.Utilities
{
    /// <summary>Telefon raqam: "+998 90 123-45-67" -> "998901234567"</summary>
    public static partial class PhoneNumber
    {
        public static string Normalize(string? value)
        {
            var digits = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
            if (digits.Length == 9) digits = "998" + digits;   // "90 123 45 67"
            return digits;
        }

        public static bool IsValid(string? value) => UzPhone().IsMatch(Normalize(value));

        [GeneratedRegex(@"^998\d{9}$")]
        private static partial Regex UzPhone();
    }
}
