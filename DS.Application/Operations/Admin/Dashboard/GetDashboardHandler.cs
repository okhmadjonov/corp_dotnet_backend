using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.Admin.Orders;
using DS.Domain.Constants;
using DS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Admin.Dashboard
{
    public class GetDashboardHandler : IRequestHandler<GetDashboardQuery, DashboardVm>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentLanguage _lang;
        private readonly IMediator _mediator;

        public GetDashboardHandler(IDSDbContext db, ICurrentLanguage lang, IMediator mediator)
        {
            _db = db;
            _lang = lang;
            _mediator = mediator;
        }

        public async Task<DashboardVm> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
        {
            var since = DateTime.UtcNow.Date.AddDays(-29);
            var customerRoleId = await _db.Roles.Where(r => r.Name == Roles.Customer).Select(r => r.Id).FirstOrDefaultAsync(cancellationToken);
            var customers = _db.Users.Where(u => _db.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == customerRoleId));
            var paid = _db.Orders.Where(o => o.Status == OrderStatus.Paid);

            var vm = new DashboardVm
            {
                Products = new ProductStats
                {
                    Total = await _db.Products.CountAsync(cancellationToken),
                    Active = await _db.Products.CountAsync(p => p.IsActive, cancellationToken),
                    Free = await _db.Products.CountAsync(p => p.Price == 0, cancellationToken),
                    WithoutFiles = await _db.Products.CountAsync(p => !p.Files.Any(), cancellationToken),
                },
                Users = new UserStats
                {
                    Customers = await customers.CountAsync(cancellationToken),
                    NewLast30Days = await customers.CountAsync(u => u.CreatedAt >= since, cancellationToken),
                    Blocked = await _db.Users.CountAsync(u => !u.IsActive, cancellationToken),
                },
                Orders = new OrderStats
                {
                    Pending = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending, cancellationToken),
                    PaidLast30Days = await paid.CountAsync(o => o.PaidAt >= since, cancellationToken),
                    RevenueLast30Days = await paid.Where(o => o.PaidAt >= since).SumAsync(o => o.TotalAmount, cancellationToken),
                    RevenueTotal = await paid.SumAsync(o => o.TotalAmount, cancellationToken),
                },
                Purchases = new PurchaseStats
                {
                    Total = await _db.Purchases.CountAsync(cancellationToken),
                    Free = await _db.Purchases.CountAsync(p => p.Source == PurchaseSource.Free, cancellationToken),
                    Last30Days = await _db.Purchases.CountAsync(p => p.CreatedAt >= since, cancellationToken),
                },
            };

            var paidRecent = await paid.Where(o => o.PaidAt >= since).Select(o => new { o.PaidAt, o.TotalAmount }).ToListAsync(cancellationToken);
            vm.SalesByDay = Enumerable.Range(0, 30).Select(i =>
            {
                var day = since.AddDays(i);
                var items = paidRecent.Where(o => o.PaidAt!.Value.Date == day).ToList();
                return new DaySales(DateOnly.FromDateTime(day), items.Count, items.Sum(o => o.TotalAmount));
            }).ToList();

            var top = await _db.Purchases.GroupBy(p => p.ProductId)
                .Select(g => new { ProductId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count).Take(5)
                .ToListAsync(cancellationToken);
            var topIds = top.Select(t => t.ProductId).ToList();
            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            var products = await _db.Products.IgnoreQueryFilters().AsNoTracking().Where(p => topIds.Contains(p.Id))
                .Select(p => new { p.Id, p.Slug, p.ViewsCount, Translations = p.Translations.ToList() })
                .ToDictionaryAsync(p => p.Id, cancellationToken);
            vm.TopProducts = top.Where(t => products.ContainsKey(t.ProductId)).Select(t =>
            {
                var p = products[t.ProductId];
                return new TopProduct(p.Id, p.Slug, languages.Pick(p.Translations, _lang.Code), t.Count, p.ViewsCount);
            }).ToList();

            vm.RecentOrders = (await _mediator.Send(new GetAdminOrdersQuery { Size = 5 }, cancellationToken)).Items;
            return vm;
        }
    }
}
