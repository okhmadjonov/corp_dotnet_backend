using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.Lookups.Queries.GetGenders;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Lookups.Queries.GetAgeCategories
{
    public class GetAgeCategoriesHandler : IRequestHandler<GetAgeCategoriesQuery, List<AgeCategoryVm>>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentLanguage _lang;

        public GetAgeCategoriesHandler(IDSDbContext db, ICurrentLanguage lang)
        {
            _db = db;
            _lang = lang;
        }

        public async Task<List<AgeCategoryVm>> Handle(GetAgeCategoriesQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var items = await _db.AgeCategories.AsNoTracking()
                .Include(x => x.Translations)
                .Where(x => x.IsActive && (request.GenderId == null || x.GenderId == request.GenderId))
                .OrderBy(x => x.GenderId).ThenBy(x => x.SortOrder).ThenBy(x => x.MinAgeMonths)
                .ToListAsync(cancellationToken);

            return items.Select(a => new AgeCategoryVm
            {
                Id = a.Id,
                GenderId = a.GenderId,
                Name = languages.Pick(a.Translations, _lang.Code),
                MinAgeMonths = a.MinAgeMonths,
                MaxAgeMonths = a.MaxAgeMonths,
            }).ToList();
        }
    }
}
