using DS.Application.Common.Exceptions;
using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.Products.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Queries.GetAdminProduct
{
    public class GetAdminProductHandler : IRequestHandler<GetAdminProductQuery, AdminProductVm>
    {
        private readonly IDSDbContext _db;
        private readonly IFileStorage _storage;

        public GetAdminProductHandler(IDSDbContext db, IFileStorage storage)
        {
            _db = db;
            _storage = storage;
        }

        public async Task<AdminProductVm> Handle(GetAdminProductQuery request, CancellationToken cancellationToken)
        {
            var p = await _db.Products.AsNoTracking().AsSplitQuery()
                .Include(x => x.Translations)
                .Include(x => x.Seasons)
                .Include(x => x.Images)
                .Include(x => x.Files)
                .Include(x => x.AgeCategory)
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Lekalo", request.Id);

            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var genderId = p.AgeCategory?.GenderId
                ?? await _db.AgeCategories.IgnoreQueryFilters().Where(a => a.Id == p.AgeCategoryId).Select(a => a.GenderId).FirstAsync(cancellationToken);

            return new AdminProductVm
            {
                Id = p.Id,
                Slug = p.Slug,
                Name = languages.ToDictionary(p.Translations),
                Description = languages.ToDictionary(p.Translations, t => t.Description),
                Price = p.Price,
                SizeRange = p.SizeRange,
                IsActive = p.IsActive,
                ViewsCount = p.ViewsCount,
                GenderId = genderId,
                AgeCategoryId = p.AgeCategoryId,
                ClothingTypeId = p.ClothingTypeId,
                SeasonIds = p.Seasons.OrderBy(s => s.SortOrder).Select(s => s.Id).ToList(),
                Images = p.Images.ToImageVms(_storage),
                Files = p.Files.ToFileVms(),
                MissingLanguages = ProductMapping.MissingLanguages(languages, p.Translations),
                PurchasesCount = await _db.Purchases.CountAsync(x => x.ProductId == p.Id, cancellationToken),
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
            };
        }
    }
}
