using DS.Application.Interfaces;
using DS.Domain.Constants;
using DS.Domain.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Common.Localization
{
    /// <summary>
    /// Til kodlari va id'lari (seed bilan yoziladi, 4 ta). Tarjima jadvallarini o'qish/yozish uchun.
    /// </summary>
    public class LanguageMap
    {
        public IReadOnlyDictionary<Guid, string> CodeById { get; }
        public IReadOnlyDictionary<string, Guid> IdByCode { get; }

        private LanguageMap(Dictionary<Guid, string> codeById)
        {
            CodeById = codeById;
            IdByCode = codeById.ToDictionary(x => x.Value, x => x.Key, StringComparer.OrdinalIgnoreCase);
        }

        public static async Task<LanguageMap> LoadAsync(IDSDbContext db, CancellationToken ct) =>
            new(await db.Languages.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Code, ct));

        /// <summary>So'ralgan tildagi qiymat; bo'lmasa o'zbekcha; bo'lmasa birinchi bo'sh bo'lmagani</summary>
        public string Pick<T>(IEnumerable<T> translations, string code, Func<T, string?>? selector = null) where T : TranslationTable
        {
            selector ??= t => t.Name;
            var list = translations as ICollection<T> ?? translations.ToList();

            string? ValueFor(string c) =>
                IdByCode.TryGetValue(c, out var id) ? list.Where(t => t.LanguageId == id).Select(selector).FirstOrDefault() : null;

            var value = ValueFor(code);
            if (string.IsNullOrWhiteSpace(value)) value = ValueFor(LanguageCodes.Default);
            if (string.IsNullOrWhiteSpace(value)) value = list.Select(selector).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
            return value ?? string.Empty;
        }

        /// <summary>Admin uchun: { "uz": "...", "uz-Cyrl": "...", "ru": "...", "en": "..." } (yo'g'i — bo'sh satr)</summary>
        public Dictionary<string, string> ToDictionary<T>(IEnumerable<T> translations, Func<T, string?>? selector = null) where T : TranslationTable
        {
            selector ??= t => t.Name;
            var list = translations.ToList();
            return LanguageCodes.All.ToDictionary(
                c => c,
                c => IdByCode.TryGetValue(c, out var id) ? list.Where(t => t.LanguageId == id).Select(selector).FirstOrDefault() ?? string.Empty : string.Empty);
        }

        /// <summary>
        /// Tarjimalarni sinxronlash: har til uchun mavjudini yangilaydi yoki yangisini qo'shadi;
        /// nomi bo'sh qolgan til o'chiriladi.
        /// </summary>
        public void Sync<T>(ICollection<T> current, Func<T> factory, Action<T, string> fill) where T : TranslationTable
        {
            foreach (var (code, languageId) in IdByCode)
            {
                var existing = current.FirstOrDefault(t => t.LanguageId == languageId);
                var item = existing ?? factory();
                item.LanguageId = languageId;
                fill(item, code);
                item.Name = item.Name.Trim();

                if (string.IsNullOrEmpty(item.Name))
                {
                    if (existing != null) current.Remove(existing);
                }
                else if (existing == null)
                {
                    current.Add(item);
                }
            }
        }
    }

    public static class TranslationInput
    {
        public static string Get(IDictionary<string, string>? values, string code) =>
            values != null && values.TryGetValue(code, out var v) ? v?.Trim() ?? string.Empty : string.Empty;

        /// <summary>Faqat ma'lum til kodlari; o'zbekcha (lotin) majburiy</summary>
        public static bool HasRequiredUz(IDictionary<string, string>? values) =>
            !string.IsNullOrWhiteSpace(Get(values, LanguageCodes.Default));

        public static bool OnlyKnownCodes(IDictionary<string, string>? values) =>
            values == null || values.Keys.All(k => LanguageCodes.All.Contains(k));
    }
}
