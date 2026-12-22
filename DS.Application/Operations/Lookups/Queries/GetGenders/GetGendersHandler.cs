using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Lookups.Queries.GetGenders
{
    public class GetGendersHandler : IRequestHandler<GetGendersQuery, List<GenderVm>>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentLanguage _lang;

        public GetGendersHandler(IDSDbContext db, ICurrentLanguage lang)
        {
            _db = db;
            _lang = lang;
        }

        public async Task<List<GenderVm>> Handle(GetGendersQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var genders = await _db.Genders.AsNoTracking()
                .Include(x => x.Translations)
                .Include(x => x.AgeCategories.Where(a => a.IsActive && !a.IsDeleted)).ThenInclude(a => a.Translations)
                .OrderBy(x => x.SortOrder)
                .ToListAsync(cancellationToken);

            return genders.Select(g => new GenderVm
            {
                Id = g.Id,
                Key = g.Key,
                Name = languages.Pick(g.Translations, _lang.Code),
                AgeCategories = g.AgeCategories
                    .OrderBy(a => a.SortOrder).ThenBy(a => a.MinAgeMonths)
                    .Select(a => new AgeCategoryVm
                    {
                        Id = a.Id,
                        GenderId = g.Id,
                        Name = languages.Pick(a.Translations, _lang.Code),
                        MinAgeMonths = a.MinAgeMonths,
                        MaxAgeMonths = a.MaxAgeMonths,
                    }).ToList(),
            }).ToList();
        }
    }
}
