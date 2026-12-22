using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Lookups.Queries.GetAdminGenders
{
    public class GetAdminGendersHandler :
        IRequestHandler<GetAdminGendersQuery, List<FixedLookupVm>>,
        IRequestHandler<GetAdminSeasonsQuery, List<FixedLookupVm>>
    {
        private readonly IDSDbContext _db;

        public GetAdminGendersHandler(IDSDbContext db) => _db = db;

        public async Task<List<FixedLookupVm>> Handle(GetAdminGendersQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var items = await _db.Genders.AsNoTracking().Include(x => x.Translations).OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
            return items.Select(x => new FixedLookupVm(x.Id, x.Key, languages.ToDictionary(x.Translations), x.SortOrder)).ToList();
        }

        public async Task<List<FixedLookupVm>> Handle(GetAdminSeasonsQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var items = await _db.Seasons.AsNoTracking().Include(x => x.Translations).OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
            return items.Select(x => new FixedLookupVm(x.Id, x.Key, languages.ToDictionary(x.Translations), x.SortOrder)).ToList();
        }
    }
}
