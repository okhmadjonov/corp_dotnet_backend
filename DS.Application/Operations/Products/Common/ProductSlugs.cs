using DS.Application.Common.Exceptions;
using DS.Application.Common.Localization;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Domain.Constants;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Common
{
    public static class ProductSlugs
    {
        /// <summary>
        /// Qo'lda berilgan slug band bo'lsa — 409. Bo'sh bo'lsa en (yo'q bo'lsa uz) nomdan yasaladi,
        /// band bo'lsa -2, -3 ... qo'shiladi.
        /// </summary>
        public static async Task<string> ResolveAsync(IDSDbContext db, string? requested, IDictionary<string, string> names, Guid? productId, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(requested))
            {
                var slug = requested.Trim();
                if (await db.Products.AnyAsync(p => p.Slug == slug && p.Id != productId, ct))
                    throw new ConflictException($"\"{slug}\" slug boshqa lekaloda bor");
                return slug;
            }

            var source = TranslationInput.Get(names, LanguageCodes.En);
            var baseSlug = Slug.From(source.Length > 0 ? source : TranslationInput.Get(names, LanguageCodes.Uz));
            if (baseSlug.Length == 0) baseSlug = "lekalo";

            var taken = await db.Products
                .Where(p => p.Id != productId && (p.Slug == baseSlug || p.Slug.StartsWith(baseSlug + "-")))
                .Select(p => p.Slug)
                .ToListAsync(ct);
            if (!taken.Contains(baseSlug)) return baseSlug;

            for (var i = 2; ; i++)
            {
                var candidate = $"{baseSlug}-{i}";
                if (!taken.Contains(candidate)) return candidate;
            }
        }
    }
}
