using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Lookups.Queries.GetClothingTypes
{
    public class GetClothingTypesHandler : IRequestHandler<GetClothingTypesQuery, List<ClothingTypeVm>>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentLanguage _lang;

        public GetClothingTypesHandler(IDSDbContext db, ICurrentLanguage lang)
        {
            _db = db;
            _lang = lang;
        }

        public async Task<List<ClothingTypeVm>> Handle(GetClothingTypesQuery request, CancellationToken cancellationToken)
        {
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var items = await _db.ClothingTypes.AsNoTracking()
                .Include(x => x.Translations)
                .Where(x => x.IsActive)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.Slug)
                .ToListAsync(cancellationToken);
            return items.Select(t => new ClothingTypeVm(t.Id, t.Slug, languages.Pick(t.Translations, _lang.Code))).ToList();
        }
    }
}
