using DS.Application.Common.Models;
using DS.Application.Operations.Catalog.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Catalog.Queries.GetProducts
{
    public class GetProductsHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductCardVm>>
    {
        private readonly ProductCards _cards;

        public GetProductsHandler(ProductCards cards) => _cards = cards;

        public async Task<PagedResult<ProductCardVm>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var lookups = await _cards.LookupsAsync(cancellationToken);
            var query = _cards.Visible();

            if (!string.IsNullOrWhiteSpace(request.Gender))
            {
                var genderId = lookups.GenderIdByKey(request.Gender);
                if (genderId == null) return Empty(request);
                var ageIds = lookups.AgeCategories.Values.Where(a => a.GenderId == genderId).Select(a => a.Id).ToList();
                query = query.Where(p => ageIds.Contains(p.AgeCategoryId));
            }
            if (request.AgeCategoryId is { } ageId)
                query = query.Where(p => p.AgeCategoryId == ageId);

            var seasonKeys = Split(request.Season);
            if (seasonKeys.Count > 0)
            {
                var seasonIds = lookups.Seasons.Values.Where(s => seasonKeys.Contains(s.Key)).Select(s => s.Id).ToList();
                query = query.Where(p => p.Seasons.Any(s => seasonIds.Contains(s.Id)));
            }

            var typeSlugs = Split(request.Type);
            if (typeSlugs.Count > 0)
            {
                var typeIds = lookups.ClothingTypes.Values.Where(t => typeSlugs.Contains(t.Slug)).Select(t => t.Id).ToList();
                query = query.Where(p => typeIds.Contains(p.ClothingTypeId));
            }

            if (string.Equals(request.Price, "free", StringComparison.OrdinalIgnoreCase))
                query = query.Where(p => p.Price == 0);
            else if (string.Equals(request.Price, "paid", StringComparison.OrdinalIgnoreCase))
                query = query.Where(p => p.Price > 0);
            if (request.MinPrice is { } min) query = query.Where(p => p.Price >= min);
            if (request.MaxPrice is { } max) query = query.Where(p => p.Price <= max);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().ToLower();
                query = query.Where(p => p.Slug.Contains(term) || p.Translations.Any(t => t.Name.ToLower().Contains(term)));
            }

            var total = await query.CountAsync(cancellationToken);
            var page = Sort(query, request.Sort).Skip(request.Skip).Take(request.SafeSize);
            var items = await _cards.BuildAsync(page, lookups, cancellationToken);
            return new PagedResult<ProductCardVm>(items, total, request.SafePage, request.SafeSize);
        }

        public static IQueryable<Product> Sort(IQueryable<Product> query, string? sort) => sort?.ToLowerInvariant() switch
        {
            "popular" => query.OrderByDescending(p => p.ViewsCount).ThenByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
            "cheap" => query.OrderBy(p => p.Price).ThenByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
            "expensive" => query.OrderByDescending(p => p.Price).ThenByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
            _ => query.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
        };

        private static HashSet<string> Split(string? value) =>
            (value ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => x.ToLowerInvariant()).ToHashSet();

        private static PagedResult<ProductCardVm> Empty(GetProductsQuery request) => new(new(), 0, request.SafePage, request.SafeSize);
    }
}
