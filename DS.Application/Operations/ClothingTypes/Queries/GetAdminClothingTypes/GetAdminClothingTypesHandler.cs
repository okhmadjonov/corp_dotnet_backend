using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.ClothingTypes.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.ClothingTypes.Queries.GetAdminClothingTypes
{
    public class GetAdminClothingTypesHandler : IRequestHandler<GetAdminClothingTypesQuery, List<AdminClothingTypeVm>>
    {
        private readonly IDSDbContext _db;

        public GetAdminClothingTypesHandler(IDSDbContext db) => _db = db;

        public async Task<List<AdminClothingTypeVm>> Handle(GetAdminClothingTypesQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var items = await _db.ClothingTypes.AsNoTracking()
                .Include(x => x.Translations)
                .Where(x => request.Id == null || x.Id == request.Id)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Slug)
                .ToListAsync(cancellationToken);

            var ids = items.Select(x => x.Id).ToList();
            var counts = await _db.Products
                .Where(p => ids.Contains(p.ClothingTypeId))
                .GroupBy(p => p.ClothingTypeId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);

            return items.Select(t => new AdminClothingTypeVm
            {
                Id = t.Id,
                Slug = t.Slug,
                Name = languages.ToDictionary(t.Translations),
                SortOrder = t.SortOrder,
                IsActive = t.IsActive,
                ProductsCount = counts.GetValueOrDefault(t.Id),
                CreatedAt = t.CreatedAt,
            }).ToList();
        }
    }
}
