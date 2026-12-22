using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.AgeCategories.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.AgeCategories.Queries.GetAdminAgeCategories
{
    public class GetAdminAgeCategoriesHandler : IRequestHandler<GetAdminAgeCategoriesQuery, List<AdminAgeCategoryVm>>
    {
        private readonly IDSDbContext _db;

        public GetAdminAgeCategoriesHandler(IDSDbContext db) => _db = db;

        public async Task<List<AdminAgeCategoryVm>> Handle(GetAdminAgeCategoriesQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var items = await _db.AgeCategories.AsNoTracking()
                .Include(x => x.Translations)
                .Include(x => x.Gender)
                .Where(x => (request.GenderId == null || x.GenderId == request.GenderId) && (request.Id == null || x.Id == request.Id))
                .OrderBy(x => x.Gender!.SortOrder).ThenBy(x => x.SortOrder).ThenBy(x => x.MinAgeMonths)
                .ToListAsync(cancellationToken);

            var ids = items.Select(x => x.Id).ToList();
            var counts = await _db.Products
                .Where(p => ids.Contains(p.AgeCategoryId))
                .GroupBy(p => p.AgeCategoryId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);

            return items.Select(a => new AdminAgeCategoryVm
            {
                Id = a.Id,
                GenderId = a.GenderId,
                Name = languages.ToDictionary(a.Translations),
                MinAgeMonths = a.MinAgeMonths,
                MaxAgeMonths = a.MaxAgeMonths,
                SortOrder = a.SortOrder,
                IsActive = a.IsActive,
                ProductsCount = counts.GetValueOrDefault(a.Id),
                CreatedAt = a.CreatedAt,
            }).ToList();
        }
    }
}
