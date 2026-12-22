using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Catalog.Common
{
    /// <summary>Saytda ko'rinadigan lekalolar va kartochkalarni yig'ish</summary>
    public class ProductCards
    {
        public static readonly TimeSpan NewPeriod = TimeSpan.FromDays(14);

        private readonly IDSDbContext _db;
        private readonly IFileStorage _storage;
        private readonly ICurrentLanguage _lang;
        private readonly ICurrentUserService _user;

        public ProductCards(IDSDbContext db, IFileStorage storage, ICurrentLanguage lang, ICurrentUserService user)
        {
            _db = db;
            _storage = storage;
            _lang = lang;
            _user = user;
        }

        /// <summary>Faol lekalo, kategoriyasi va turi ham faol (o'chirilmagan)</summary>
        public IQueryable<Product> Visible() =>
            _db.Products.AsNoTracking()
                .Where(p => p.IsActive
                    && _db.AgeCategories.Any(a => a.Id == p.AgeCategoryId && a.IsActive)
                    && _db.ClothingTypes.Any(t => t.Id == p.ClothingTypeId && t.IsActive));

        public Task<LookupData> LookupsAsync(CancellationToken ct) => LookupData.LoadAsync(_db, _lang.Code, ct);

        /// <summary>Tartiblangan va sahifalangan so'rovdan kartochkalar (tartib saqlanadi)</summary>
        public async Task<List<ProductCardVm>> BuildAsync(IQueryable<Product> query, LookupData lookups, CancellationToken ct)
        {
            var rows = await query
                .Select(p => new
                {
                    p.Id, p.Slug, p.Price, p.SizeRange, p.ViewsCount, p.AgeCategoryId, p.ClothingTypeId, p.CreatedAt,
                    Translations = p.Translations.ToList(),
                    Image = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.CreatedAt)
                        .Select(i => new { i.Path, i.ThumbnailPath }).FirstOrDefault(),
                    SeasonIds = p.Seasons.Select(s => s.Id).ToList(),
                })
                .ToListAsync(ct);

            var markers = await MarkersAsync(rows.Select(r => r.Id).ToList(), ct);
            var newSince = DateTime.UtcNow - NewPeriod;

            return rows.Select(r =>
            {
                var card = new ProductCardVm
                {
                    Id = r.Id,
                    Slug = r.Slug,
                    Name = lookups.Languages.Pick(r.Translations, lookups.Lang),
                    Price = r.Price,
                    SizeRange = r.SizeRange,
                    ImageUrl = _storage.PublicUrl(r.Image?.Path),
                    ThumbnailUrl = _storage.PublicUrl(r.Image?.ThumbnailPath ?? r.Image?.Path),
                    ViewsCount = r.ViewsCount,
                    IsNew = r.CreatedAt >= newSince,
                    CreatedAt = r.CreatedAt,
                };
                Fill(card, lookups, r.AgeCategoryId, r.ClothingTypeId, r.SeasonIds, markers);
                return card;
            }).ToList();
        }

        public void Fill(ProductCardVm card, LookupData lookups, Guid ageCategoryId, Guid clothingTypeId, IEnumerable<Guid> seasonIds, Markers markers)
        {
            card.AgeCategory = lookups.AgeCategories.GetValueOrDefault(ageCategoryId);
            card.Gender = lookups.GenderOfAge(ageCategoryId);
            card.ClothingType = lookups.ClothingTypes.GetValueOrDefault(clothingTypeId);
            card.Seasons = seasonIds.Select(id => lookups.Seasons.GetValueOrDefault(id)).OfType<SeasonRef>()
                .OrderBy(s => s.Key switch { "winter" => 1, "spring" => 2, "summer" => 3, _ => 4 }).ToList();
            card.IsFavorite = markers.Favorites.Contains(card.Id);
            card.InCart = markers.Cart.Contains(card.Id);
            card.IsPurchased = markers.Purchased.Contains(card.Id);
        }

        public record Markers(HashSet<Guid> Favorites, HashSet<Guid> Cart, HashSet<Guid> Purchased)
        {
            public static readonly Markers Empty = new(new(), new(), new());
        }

        public async Task<Markers> MarkersAsync(List<Guid> productIds, CancellationToken ct)
        {
            var userId = _user.UserId;
            if (userId == Guid.Empty || productIds.Count == 0) return Markers.Empty;

            var favorites = await _db.Favorites.Where(x => x.UserId == userId && productIds.Contains(x.ProductId)).Select(x => x.ProductId).ToListAsync(ct);
            var cart = await _db.CartItems.Where(x => x.UserId == userId && productIds.Contains(x.ProductId)).Select(x => x.ProductId).ToListAsync(ct);
            var purchased = await _db.Purchases.Where(x => x.UserId == userId && productIds.Contains(x.ProductId)).Select(x => x.ProductId).ToListAsync(ct);
            return new Markers(favorites.ToHashSet(), cart.ToHashSet(), purchased.ToHashSet());
        }
    }
}
