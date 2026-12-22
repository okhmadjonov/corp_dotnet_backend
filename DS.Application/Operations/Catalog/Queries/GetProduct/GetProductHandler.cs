using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using DS.Application.Operations.Catalog.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Catalog.Queries.GetProduct
{
    public class GetProductHandler : IRequestHandler<GetProductQuery, ProductDetailVm>
    {
        private readonly ProductCards _cards;
        private readonly IFileStorage _storage;

        public GetProductHandler(ProductCards cards, IFileStorage storage)
        {
            _cards = cards;
            _storage = storage;
        }

        public async Task<ProductDetailVm> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var slug = (request.Slug ?? string.Empty).Trim().ToLowerInvariant();
            var visible = _cards.Visible().Where(p => p.Slug == slug);

            // atomik: parallel so'rovlarda ham yo'qolmaydi
            if (request.CountView)
            {
                var updated = await visible.ExecuteUpdateAsync(s => s.SetProperty(p => p.ViewsCount, p => p.ViewsCount + 1), cancellationToken);
                if (updated == 0) throw new NotFoundException("Lekalo topilmadi");
            }

            var p = await visible.AsSplitQuery()
                .Include(x => x.Translations)
                .Include(x => x.Images)
                .Include(x => x.Files)
                .Include(x => x.Seasons)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Lekalo topilmadi");

            var lookups = await _cards.LookupsAsync(cancellationToken);
            var markers = await _cards.MarkersAsync(new List<Guid> { p.Id }, cancellationToken);
            var images = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ThenBy(i => i.CreatedAt).ToList();

            var vm = new ProductDetailVm
            {
                Id = p.Id,
                Slug = p.Slug,
                Name = lookups.Languages.Pick(p.Translations, lookups.Lang),
                Description = lookups.Languages.Pick(p.Translations, lookups.Lang, t => t.Description),
                Price = p.Price,
                SizeRange = p.SizeRange,
                ViewsCount = p.ViewsCount,
                IsNew = p.CreatedAt >= DateTime.UtcNow - ProductCards.NewPeriod,
                CreatedAt = p.CreatedAt,
                ImageUrl = _storage.PublicUrl(images.FirstOrDefault()?.Path),
                ThumbnailUrl = _storage.PublicUrl(images.FirstOrDefault()?.ThumbnailPath ?? images.FirstOrDefault()?.Path),
                Images = images.Select(i => new CatalogImageVm(_storage.PublicUrl(i.Path), _storage.PublicUrl(i.ThumbnailPath ?? i.Path), i.IsMain)).ToList(),
                Files = p.Files.OrderBy(f => f.SortOrder).ThenBy(f => f.CreatedAt)
                    .Select(f => new CatalogFileVm(f.Id, f.OriginalName, f.FileType, f.SizeBytes)).ToList(),
            };
            _cards.Fill(vm, lookups, p.AgeCategoryId, p.ClothingTypeId, p.Seasons.Select(s => s.Id), markers);
            return vm;
        }
    }
}
