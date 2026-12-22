using DS.Application.Interfaces;
using DS.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Common.Localization
{
    public record GenderRef(Guid Id, string Key, string Name);
    public record SeasonRef(Guid Id, string Key, string Name);
    public record AgeCategoryRef(Guid Id, Guid GenderId, string Name, int? MinAgeMonths, int? MaxAgeMonths);
    public record ClothingTypeRef(Guid Id, string Slug, string Name);

    /// <summary>
    /// Kichik ma'lumotnomalar (jins, fasl, yosh, kiyim turi) — bitta so'rovda xotiraga yuklanadi va
    /// mahsulot kartochkalarini tarjima bilan to'ldirishda ishlatiladi.
    /// </summary>
    public class LookupData
    {
        public LanguageMap Languages { get; private init; } = null!;
        public string Lang { get; private init; } = string.Empty;

        public Dictionary<Guid, GenderRef> Genders { get; private init; } = new();
        public Dictionary<Guid, SeasonRef> Seasons { get; private init; } = new();
        public Dictionary<Guid, AgeCategoryRef> AgeCategories { get; private init; } = new();
        public Dictionary<Guid, ClothingTypeRef> ClothingTypes { get; private init; } = new();

        public static async Task<LookupData> LoadAsync(IDSDbContext db, string lang, CancellationToken ct)
        {
            var languages = await LanguageMap.LoadAsync(db, ct);

            var genders = await db.Genders.AsNoTracking().Include(x => x.Translations).ToListAsync(ct);
            var seasons = await db.Seasons.AsNoTracking().Include(x => x.Translations).ToListAsync(ct);
            // o'chirilgan kategoriyalar ham: eski mahsulot/xaridlarda nomi chiqsin
            var ages = await db.AgeCategories.IgnoreQueryFilters().AsNoTracking().Include(x => x.Translations).ToListAsync(ct);
            var types = await db.ClothingTypes.IgnoreQueryFilters().AsNoTracking().Include(x => x.Translations).ToListAsync(ct);

            return new LookupData
            {
                Languages = languages,
                Lang = lang,
                Genders = genders.ToDictionary(x => x.Id, x => new GenderRef(x.Id, x.Key, languages.Pick(x.Translations, lang))),
                Seasons = seasons.ToDictionary(x => x.Id, x => new SeasonRef(x.Id, x.Key, languages.Pick(x.Translations, lang))),
                AgeCategories = ages.ToDictionary(x => x.Id, x => new AgeCategoryRef(x.Id, x.GenderId, languages.Pick(x.Translations, lang), x.MinAgeMonths, x.MaxAgeMonths)),
                ClothingTypes = types.ToDictionary(x => x.Id, x => new ClothingTypeRef(x.Id, x.Slug, languages.Pick(x.Translations, lang))),
            };
        }

        public GenderRef? GenderOfAge(Guid ageCategoryId) =>
            AgeCategories.TryGetValue(ageCategoryId, out var a) && Genders.TryGetValue(a.GenderId, out var g) ? g : null;

        public Guid? GenderIdByKey(string? key) =>
            string.IsNullOrWhiteSpace(key) ? null : Genders.Values.FirstOrDefault(g => g.Key.Equals(key, StringComparison.OrdinalIgnoreCase))?.Id;
    }
}
