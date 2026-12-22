using DS.Application.Common.Exceptions;
using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.Products.Common;
using DS.Application.Operations.Products.Queries.GetAdminProduct;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Commands.SaveProduct
{
    public class SaveProductHandler : IRequestHandler<SaveProductCommand, AdminProductVm>
    {
        private readonly IDSDbContext _db;
        private readonly IMediator _mediator;

        public SaveProductHandler(IDSDbContext db, IMediator mediator)
        {
            _db = db;
            _mediator = mediator;
        }

        public async Task<AdminProductVm> Handle(SaveProductCommand request, CancellationToken cancellationToken)
        {
            Product product;
            if (request.Id is { } id)
            {
                product = await _db.Products.AsSplitQuery()
                    .Include(x => x.Translations)
                    .Include(x => x.Seasons)
                    .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                    ?? throw new NotFoundException("Lekalo", id);
            }
            else
            {
                product = new Product();
                _db.Products.Add(product);
            }

            // tanlangan kategoriya/tur o'chirilmagan bo'lishi kerak; nofaol bo'lsa ham mavjud lekaloda qolishi mumkin
            var ageOk = await _db.AgeCategories.AnyAsync(a => a.Id == request.AgeCategoryId && (a.IsActive || a.Id == product.AgeCategoryId), cancellationToken);
            if (!ageOk) throw new BadRequestException("Yosh kategoriyasi topilmadi yoki nofaol");
            var typeOk = await _db.ClothingTypes.AnyAsync(t => t.Id == request.ClothingTypeId && (t.IsActive || t.Id == product.ClothingTypeId), cancellationToken);
            if (!typeOk) throw new BadRequestException("Kiyim turi topilmadi yoki nofaol");

            var seasonIds = request.SeasonIds.Distinct().ToList();
            var seasons = await _db.Seasons.Where(s => seasonIds.Contains(s.Id)).ToListAsync(cancellationToken);
            if (seasons.Count != seasonIds.Count) throw new BadRequestException("Fasl topilmadi");

            product.Slug = await ProductSlugs.ResolveAsync(_db, request.Slug, request.Name, request.Id, cancellationToken);
            product.Price = request.Price;
            product.SizeRange = string.IsNullOrWhiteSpace(request.SizeRange) ? null : request.SizeRange.Trim();
            product.AgeCategoryId = request.AgeCategoryId;
            product.ClothingTypeId = request.ClothingTypeId;
            product.IsActive = request.IsActive;

            foreach (var season in product.Seasons.Where(s => !seasonIds.Contains(s.Id)).ToList())
                product.Seasons.Remove(season);
            foreach (var season in seasons.Where(s => product.Seasons.All(x => x.Id != s.Id)))
                product.Seasons.Add(season);

            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            languages.Sync(product.Translations, () => new ProductTranslate(), (t, code) =>
            {
                t.Name = TranslationInput.Get(request.Name, code);
                var description = TranslationInput.Get(request.Description, code);
                t.Description = description.Length == 0 ? null : description;
            });

            await _db.SaveChangesAsync(cancellationToken);
            return await _mediator.Send(new GetAdminProductQuery(product.Id), cancellationToken);
        }
    }
}
