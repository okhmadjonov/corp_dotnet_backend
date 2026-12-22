using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Domain.Constants;
using DS.Domain.Models;

namespace DS.Application.Operations.Products.Common
{
    public static class ProductMapping
    {
        public static List<ProductImageVm> ToImageVms(this IEnumerable<ProductImage> images, IFileStorage storage) =>
            images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.CreatedAt)
                .Select(i => new ProductImageVm(i.Id, storage.PublicUrl(i.Path), storage.PublicUrl(i.ThumbnailPath ?? i.Path), i.IsMain, i.SortOrder))
                .ToList();

        public static List<ProductFileVm> ToFileVms(this IEnumerable<ProductFile> files) =>
            files.OrderBy(f => f.SortOrder).ThenBy(f => f.CreatedAt)
                .Select(f => new ProductFileVm(f.Id, f.OriginalName, f.FileType, f.ContentType, f.SizeBytes, f.SortOrder, f.CreatedAt))
                .ToList();

        /// <summary>Nomi yozilmagan tillar (admin ro'yxatida ogohlantirish uchun)</summary>
        public static List<string> MissingLanguages(LanguageMap languages, IEnumerable<ProductTranslate> translations)
        {
            var filled = translations.Where(t => !string.IsNullOrWhiteSpace(t.Name))
                .Select(t => languages.CodeById.GetValueOrDefault(t.LanguageId))
                .ToHashSet();
            return LanguageCodes.All.Where(c => !filled.Contains(c)).ToList();
        }

        public static string? MainThumbnail(this IEnumerable<ProductImage> images, IFileStorage storage)
        {
            var main = images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.CreatedAt).FirstOrDefault();
            return main == null ? null : storage.PublicUrl(main.ThumbnailPath ?? main.Path);
        }
    }
}
