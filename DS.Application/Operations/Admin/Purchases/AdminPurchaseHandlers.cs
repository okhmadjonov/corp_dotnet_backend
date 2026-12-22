using DS.Application.Common.Exceptions;
using DS.Application.Common.Localization;
using DS.Application.Common.Models;
using DS.Application.Interfaces;
using DS.Application.Operations.Admin.Orders;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Admin.Purchases
{
    public class AdminPurchaseHandlers :
        IRequestHandler<GetAdminPurchasesQuery, PagedResult<AdminPurchaseVm>>,
        IRequestHandler<GrantPurchaseCommand, AdminPurchaseVm>,
        IRequestHandler<RevokePurchaseCommand, Unit>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentUserService _user;
        private readonly ICurrentLanguage _lang;
        private readonly IFileStorage _storage;

        public AdminPurchaseHandlers(IDSDbContext db, ICurrentUserService user, ICurrentLanguage lang, IFileStorage storage)
        {
            _db = db;
            _user = user;
            _lang = lang;
            _storage = storage;
        }

        public async Task<PagedResult<AdminPurchaseVm>> Handle(GetAdminPurchasesQuery request, CancellationToken cancellationToken)
        {
            var query = _db.Purchases.AsNoTracking();
            if (request.UserId is { } userId) query = query.Where(p => p.UserId == userId);
            if (request.ProductId is { } productId) query = query.Where(p => p.ProductId == productId);
            if (request.Source is { } source) query = query.Where(p => p.Source == source);
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().TrimStart('+').ToLower();
                var users = _db.Users.IgnoreQueryFilters();
                var names = _db.ProductTranslates;
                query = query.Where(p =>
                    users.Any(u => u.Id == p.UserId && (u.PhoneNumber!.Contains(term) || u.FullName.ToLower().Contains(term)))
                    || names.Any(t => t.ProductId == p.ProductId && t.Name.ToLower().Contains(term)));
            }

            var total = await query.CountAsync(cancellationToken);
            var page = await query.OrderByDescending(p => p.CreatedAt).Skip(request.Skip).Take(request.SafeSize).ToListAsync(cancellationToken);
            return new PagedResult<AdminPurchaseVm>(await ToVmsAsync(page, cancellationToken), total, request.SafePage, request.SafeSize);
        }

        public async Task<AdminPurchaseVm> Handle(GrantPurchaseCommand request, CancellationToken cancellationToken)
        {
            if (!await _db.Users.AnyAsync(u => u.Id == request.UserId, cancellationToken))
                throw new NotFoundException("Foydalanuvchi", request.UserId);
            if (!await _db.Products.AnyAsync(p => p.Id == request.ProductId, cancellationToken))
                throw new NotFoundException("Lekalo", request.ProductId);
            if (await _db.Purchases.AnyAsync(p => p.UserId == request.UserId && p.ProductId == request.ProductId, cancellationToken))
                throw new ConflictException("Bu foydalanuvchida bu lekalo allaqachon bor");

            var purchase = new Purchase
            {
                UserId = request.UserId,
                ProductId = request.ProductId,
                Source = PurchaseSource.AdminGrant,
                GrantedById = _user.UserId,
                CreatedAt = DateTime.UtcNow,
            };
            _db.Purchases.Add(purchase);
            _db.CartItems.RemoveRange(await _db.CartItems.Where(c => c.UserId == request.UserId && c.ProductId == request.ProductId).ToListAsync(cancellationToken));
            await _db.SaveChangesAsync(cancellationToken);

            return (await ToVmsAsync(new List<Purchase> { purchase }, cancellationToken)).Single();
        }

        public async Task<Unit> Handle(RevokePurchaseCommand request, CancellationToken cancellationToken)
        {
            var purchase = await _db.Purchases.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Xarid", request.Id);
            if (purchase.Source != PurchaseSource.AdminGrant)
                throw new ConflictException("Faqat admin bergan ruxsatni bekor qilish mumkin");

            _db.Purchases.Remove(purchase);
            await _db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }

        private async Task<List<AdminPurchaseVm>> ToVmsAsync(List<Purchase> purchases, CancellationToken ct)
        {
            var languages = await LanguageMap.LoadAsync(_db, ct);
            var productIds = purchases.Select(p => p.ProductId).Distinct().ToList();
            var products = await _db.Products.IgnoreQueryFilters().AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .Select(p => new
                {
                    p.Id, p.Slug, p.IsDeleted,
                    Translations = p.Translations.ToList(),
                    Thumb = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ThumbnailPath ?? i.Path).FirstOrDefault(),
                })
                .ToDictionaryAsync(p => p.Id, ct);
            var orderIds = purchases.Where(p => p.OrderId != null).Select(p => p.OrderId!.Value).Distinct().ToList();
            var orders = await _db.Orders.Where(o => orderIds.Contains(o.Id)).ToDictionaryAsync(o => o.Id, o => o.Number, ct);
            var users = await UserRefs.LoadAsync(_db, purchases.Select(p => p.UserId).Concat(purchases.Where(p => p.GrantedById != null).Select(p => p.GrantedById!.Value)), ct);

            return purchases.Select(p =>
            {
                var product = products.GetValueOrDefault(p.ProductId);
                return new AdminPurchaseVm
                {
                    Id = p.Id,
                    User = users.GetValueOrDefault(p.UserId),
                    ProductId = p.ProductId,
                    ProductName = product == null ? string.Empty : languages.Pick(product.Translations, _lang.Code),
                    Slug = product?.Slug ?? string.Empty,
                    ProductDeleted = product?.IsDeleted ?? true,
                    ThumbnailUrl = _storage.PublicUrl(product?.Thumb),
                    Source = p.Source,
                    OrderId = p.OrderId,
                    OrderNumber = p.OrderId is { } o ? orders.GetValueOrDefault(o) : null,
                    GrantedBy = p.GrantedById is { } g ? users.GetValueOrDefault(g) : null,
                    CreatedAt = p.CreatedAt,
                };
            }).ToList();
        }
    }
}
