using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Lookups.Queries.GetLanguages
{
    public class GetLanguagesHandler : IRequestHandler<GetLanguagesQuery, List<LanguageVm>>
    {
        private readonly IDSDbContext _db;

        public GetLanguagesHandler(IDSDbContext db) => _db = db;

        public Task<List<LanguageVm>> Handle(GetLanguagesQuery request, CancellationToken cancellationToken) =>
            _db.Languages.AsNoTracking()
                .OrderBy(x => x.SortOrder)
                .Select(x => new LanguageVm(x.Code, x.Name, x.IsDefault))
                .ToListAsync(cancellationToken);
    }
}
