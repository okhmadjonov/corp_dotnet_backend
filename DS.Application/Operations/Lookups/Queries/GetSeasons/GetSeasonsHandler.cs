using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Lookups.Queries.GetSeasons
{
    public class GetSeasonsHandler : IRequestHandler<GetSeasonsQuery, List<SeasonVm>>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentLanguage _lang;

        public GetSeasonsHandler(IDSDbContext db, ICurrentLanguage lang)
        {
            _db = db;
            _lang = lang;
        }

        public async Task<List<SeasonVm>> Handle(GetSeasonsQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var seasons = await _db.Seasons.AsNoTracking().Include(x => x.Translations).OrderBy(x => x.SortOrder).ToListAsync(cancellationToken);
            return seasons.Select(s => new SeasonVm(s.Id, s.Key, languages.Pick(s.Translations, _lang.Code))).ToList();
        }
    }
}
