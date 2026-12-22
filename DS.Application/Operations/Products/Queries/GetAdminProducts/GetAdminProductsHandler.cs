using DS.Application.Common.Localization;
using DS.Application.Common.Models;
using DS.Application.Interfaces;
using DS.Application.Operations.Products.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Queries.GetAdminProducts
{
    public class GetAdminProductsHandler : IRequestHandler<GetAdminProductsQuery, PagedResult<AdminProductListItemVm>>
    {
        private readonly IDSDbContext _db;
        private readonly IFileStorage _storage;
        private readonly ICurrentLanguage _lang;

        public GetAdminProductsHandler(IDSDbContext db, IFileStorage storage, ICurrentLanguage lang)
        {
            _db = db;
            _storage = storage;
            _lang = lang;
        }

        public async Task<PagedResult<AdminProductListItemVm>> Handle(GetAdminProductsQuery request, CancellationToken cancellationToken)
        {
            var lookups = await LookupData.LoadAsync(_db, _lang.Code, cancellationToken);
            var languages = lookups.Languages;

            var query = _db.Products.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().ToLower();
                query = query.Where(p => p.Slug.Contains(term) || p.Translations.Any(t => t.Name.ToLower().Contains(term)));
            }
            if (request.GenderId is { } genderId)
                query = query.Where(p => _db.AgeCategories.IgnoreQueryFilters().Any(a => a.Id == p.AgeCategoryId && a.GenderId == genderId));
            if (request.AgeCategoryId is { } ageId)
                query = query.Where(p => p.AgeCategoryId == ageId);
            if (request.ClothingTypeId is { } typeId)
                query = query.Where(p => p.ClothingTypeId == typeId);
            if (request.SeasonId is { } seasonId)
                query = query.Where(p => p.Seasons.Any(s => s.Id == seasonId));
            if (request.IsActive is { } active)
                query = query.Where(p => p.IsActive == active);
            if (string.Equals(request.Price, "free", StringComparison.OrdinalIgnoreCase))
                query = query.Where(p => p.Price == 0);
            else if (string.Equals(request.Price, "paid", StringComparison.OrdinalIgnoreCase))
                query = query.Where(p => p.Price > 0);
            if (!string.IsNullOrWhiteSpace(request.MissingLanguage) && languages.IdByCode.TryGetValue(request.MissingLanguage, out var missingId))
                query = query.Where(p => !p.Translations.Any(t => t.LanguageId == missingId && t.Name != ""));

            query = request.Sort?.ToLowerInvariant() switch
            {
                "old" => query.OrderBy(p => p.CreatedAt),
                "popular" => query.OrderByDescending(p => p.ViewsCount).ThenByDescending(p => p.CreatedAt),
                "cheap" => query.OrderBy(p => p.Price).ThenByDescending(p => p.CreatedAt),
                "expensive" => query.OrderByDescending(p => p.Price).ThenByDescending(p => p.CreatedAt),
                "name" => query.OrderBy(p => p.Slug),
                _ => query.OrderByDescending(p => p.CreatedAt),
            };

            var total = await query.CountAsync(cancellationToken);
            var page = await query.Skip(request.Skip).Take(request.SafeSize)
                .Select(p => new
                {
                    p.Id, p.Slug, p.Price, p.SizeRange, p.IsActive, p.ViewsCount, p.AgeCategoryId, p.ClothingTypeId, p.CreatedAt,
                    Translations = p.Translations.ToList(),
                    Images = p.Images.ToList(),
                    FilesCount = p.Files.Count,
                    PurchasesCount = _db.Purchases.Count(x => x.ProductId == p.Id),
                })
                .ToListAsync(cancellationToken);

            var items = page.Select(p =>
            {
                var age = lookups.AgeCategories.GetValueOrDefault(p.AgeCategoryId);
                return new AdminProductListItemVm
                {
                    Id = p.Id,
                    Slug = p.Slug,
                    Name = languages.Pick(p.Translations, _lang.Code),
                    Price = p.Price,
                    SizeRange = p.SizeRange,
                    IsActive = p.IsActive,
                    ViewsCount = p.ViewsCount,
                    GenderId = age?.GenderId ?? Guid.Empty,
                    AgeCategoryId = p.AgeCategoryId,
                    ClothingTypeId = p.ClothingTypeId,
                    AgeCategory = age?.Name ?? string.Empty,
                    Gender = age == null ? string.Empty : lookups.Genders.GetValueOrDefault(age.GenderId)?.Name ?? string.Empty,
                    ClothingType = lookups.ClothingTypes.GetValueOrDefault(p.ClothingTypeId)?.Name ?? string.Empty,
                    ThumbnailUrl = p.Images.MainThumbnail(_storage),
                    ImagesCount = p.Images.Count,
                    FilesCount = p.FilesCount,
                    PurchasesCount = p.PurchasesCount,
                    MissingLanguages = ProductMapping.MissingLanguages(languages, p.Translations),
                    CreatedAt = p.CreatedAt,
                };
            }).ToList();

            return new PagedResult<AdminProductListItemVm>(items, total, request.SafePage, request.SafeSize);
        }
    }
}
