using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using DS.Application.Operations.Catalog.Common;
using DS.Application.Operations.Products.Common;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Purchases
{
    public class PurchaseHandlers :
        IRequestHandler<GetMyPurchasesQuery, List<MyPurchaseVm>>,
        IRequestHandler<ClaimFreeProductCommand, MyPurchaseVm>,
        IRequestHandler<DownloadFileQuery, FileDownloadVm>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentUserService _user;
        private readonly ProductCards _cards;
        private readonly IFileStorage _storage;

        public PurchaseHandlers(IDSDbContext db, ICurrentUserService user, ProductCards cards, IFileStorage storage)
        {
            _db = db;
            _user = user;
            _cards = cards;
            _storage = storage;
        }

        public async Task<List<MyPurchaseVm>> Handle(GetMyPurchasesQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            return await LoadAsync(_db.Purchases.Where(x => x.UserId == userId), cancellationToken);
        }

        public async Task<MyPurchaseVm> Handle(ClaimFreeProductCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            var product = await _cards.Visible().Where(p => p.Id == request.ProductId).Select(p => new { p.Price }).FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Lekalo", request.ProductId);

            if (!await _db.Purchases.AnyAsync(x => x.UserId == userId && x.ProductId == request.ProductId, cancellationToken))
            {
                if (product.Price > 0)
                    throw new BadRequestException("Bu lekalo pullik — savatcha orqali sotib oling");

                _db.Purchases.Add(new Purchase { UserId = userId, ProductId = request.ProductId, Source = PurchaseSource.Free, CreatedAt = DateTime.UtcNow });
                await _db.CartItems.Where(c => c.UserId == userId && c.ProductId == request.ProductId).ExecuteDeleteAsync(cancellationToken);
                try
                {
                    await _db.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateException)
                {
                    // parallel ikkinchi bosish — xarid allaqachon yozilgan
                }
            }

            return (await LoadAsync(_db.Purchases.Where(x => x.UserId == userId && x.ProductId == request.ProductId), cancellationToken)).Single();
        }

        public async Task<FileDownloadVm> Handle(DownloadFileQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            var file = await _db.ProductFiles.AsNoTracking()
                .Where(f => f.Id == request.FileId && _db.Purchases.Any(x => x.UserId == userId && x.ProductId == f.ProductId))
                .FirstOrDefaultAsync(cancellationToken);
            if (file == null)
            {
                var exists = await _db.ProductFiles.AnyAsync(f => f.Id == request.FileId, cancellationToken);
                throw exists ? new ForbiddenException("Bu lekalo faylini yuklab olish uchun avval uni sotib oling") : new NotFoundException("Fayl", request.FileId);
            }

            var stream = _storage.OpenPrivate(file.StoredName) ?? throw new NotFoundException("Fayl diskda topilmadi");
            return new FileDownloadVm(stream, file.ContentType, file.OriginalName);
        }

        private async Task<List<MyPurchaseVm>> LoadAsync(IQueryable<Purchase> purchases, CancellationToken ct)
        {
            var lookups = await _cards.LookupsAsync(ct);
            var rows = await purchases.AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.ProductId, x.Source, x.OrderId, x.CreatedAt,
                    Product = _db.Products.IgnoreQueryFilters()
                        .Where(p => p.Id == x.ProductId)
                        .Select(p => new
                        {
                            p.Slug, p.IsActive, p.IsDeleted,
                            Translations = p.Translations.ToList(),
                            Thumb = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ThumbnailPath ?? i.Path).FirstOrDefault(),
                            Files = p.Files.OrderBy(f => f.SortOrder).ThenBy(f => f.CreatedAt)
                                .Select(f => new { f.Id, f.OriginalName, f.FileType, f.SizeBytes }).ToList(),
                        })
                        .First(),
                })
                .ToListAsync(ct);

            return rows.Select(r => new MyPurchaseVm
            {
                ProductId = r.ProductId,
                Slug = r.Product.IsDeleted || !r.Product.IsActive ? null : r.Product.Slug,
                Name = lookups.Languages.Pick(r.Product.Translations, lookups.Lang),
                ThumbnailUrl = _storage.PublicUrl(r.Product.Thumb),
                Source = r.Source,
                OrderId = r.OrderId,
                PurchasedAt = r.CreatedAt,
                Files = r.Product.Files.Select(f => new DownloadFileVm(f.Id, f.OriginalName, f.FileType, f.SizeBytes, $"/api/v1/downloads/{f.Id}")).ToList(),
            }).ToList();
        }
    }
}
