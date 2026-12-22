using DS.Application.Common.Exceptions;
using DS.Application.Common.Models;
using DS.Application.Interfaces;
using DS.Application.Operations.Orders.Common;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Admin.Orders
{
    public class AdminOrderHandlers :
        IRequestHandler<GetAdminOrdersQuery, PagedResult<AdminOrderVm>>,
        IRequestHandler<GetOrderCountsQuery, OrderCountsVm>,
        IRequestHandler<GetAdminOrderQuery, AdminOrderVm>,
        IRequestHandler<MarkOrderPaidCommand, AdminOrderVm>,
        IRequestHandler<AdminCancelOrderCommand, AdminOrderVm>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentUserService _user;
        private readonly IFileStorage _storage;

        public AdminOrderHandlers(IDSDbContext db, ICurrentUserService user, IFileStorage storage)
        {
            _db = db;
            _user = user;
            _storage = storage;
        }

        public async Task<PagedResult<AdminOrderVm>> Handle(GetAdminOrdersQuery request, CancellationToken cancellationToken)
        {
            var query = _db.Orders.AsNoTracking();
            if (request.Status is { } status) query = query.Where(o => o.Status == status);
            if (request.UserId is { } userId) query = query.Where(o => o.UserId == userId);
            if (request.From is { } from) query = query.Where(o => o.CreatedAt >= from);
            if (request.To is { } to) query = query.Where(o => o.CreatedAt <= to);
            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var term = request.Search.Trim().TrimStart('#', '+');
                var users = _db.Users.IgnoreQueryFilters();
                query = long.TryParse(term, out var number)
                    ? query.Where(o => o.Number == number || users.Any(u => u.Id == o.UserId && u.PhoneNumber!.Contains(term)))
                    : query.Where(o => users.Any(u => u.Id == o.UserId && u.FullName.ToLower().Contains(term.ToLower())));
            }

            var total = await query.CountAsync(cancellationToken);
            var orders = await query.Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Skip(request.Skip).Take(request.SafeSize)
                .ToListAsync(cancellationToken);
            return new PagedResult<AdminOrderVm>(await ToVmsAsync(orders, cancellationToken), total, request.SafePage, request.SafeSize);
        }

        public async Task<OrderCountsVm> Handle(GetOrderCountsQuery request, CancellationToken cancellationToken)
        {
            var counts = await _db.Orders.GroupBy(o => o.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(cancellationToken);
            int Of(OrderStatus s) => counts.FirstOrDefault(c => c.Key == s)?.Count ?? 0;
            return new OrderCountsVm(counts.Sum(c => c.Count), Of(OrderStatus.Pending), Of(OrderStatus.Paid), Of(OrderStatus.Cancelled), Of(OrderStatus.Failed));
        }

        public async Task<AdminOrderVm> Handle(GetAdminOrderQuery request, CancellationToken cancellationToken) =>
            (await ToVmsAsync(new List<Order> { await LoadAsync(request.Id, cancellationToken) }, cancellationToken)).Single();

        public async Task<AdminOrderVm> Handle(MarkOrderPaidCommand request, CancellationToken cancellationToken)
        {
            var order = await LoadAsync(request.Id, cancellationToken);
            if (order.Status != OrderStatus.Pending)
                throw new ConflictException($"Buyurtma holati: {order.Status}. Faqat to'lov kutilayotganini tasdiqlash mumkin");

            order.Status = OrderStatus.Paid;
            order.PaidAt = DateTime.UtcNow;
            order.ConfirmedById = _user.UserId;

            var productIds = order.Items.Select(i => i.ProductId).ToList();
            var owned = await _db.Purchases.Where(p => p.UserId == order.UserId && productIds.Contains(p.ProductId)).Select(p => p.ProductId).ToListAsync(cancellationToken);
            foreach (var productId in productIds.Except(owned).Distinct())
            {
                _db.Purchases.Add(new Purchase
                {
                    UserId = order.UserId,
                    ProductId = productId,
                    Source = PurchaseSource.Order,
                    OrderId = order.Id,
                    CreatedAt = DateTime.UtcNow,
                });
            }
            _db.CartItems.RemoveRange(await _db.CartItems.Where(c => c.UserId == order.UserId && productIds.Contains(c.ProductId)).ToListAsync(cancellationToken));

            await _db.SaveChangesAsync(cancellationToken);
            return await Handle(new GetAdminOrderQuery(order.Id), cancellationToken);
        }

        public async Task<AdminOrderVm> Handle(AdminCancelOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await LoadAsync(request.Id, cancellationToken);
            if (order.Status != OrderStatus.Pending)
                throw new ConflictException($"Buyurtma holati: {order.Status}. Faqat to'lov kutilayotganini bekor qilish mumkin");

            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
            return await Handle(new GetAdminOrderQuery(order.Id), cancellationToken);
        }

        private async Task<Order> LoadAsync(Guid id, CancellationToken ct) =>
            await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct) ?? throw new NotFoundException("Buyurtma", id);

        private async Task<List<AdminOrderVm>> ToVmsAsync(List<Order> orders, CancellationToken ct)
        {
            var products = await OrderProducts.LoadAsync(_db, orders.SelectMany(o => o.Items).Select(i => i.ProductId), ct);
            var userIds = orders.Select(o => o.UserId).Concat(orders.Where(o => o.ConfirmedById != null).Select(o => o.ConfirmedById!.Value)).Distinct().ToList();
            var users = await UserRefs.LoadAsync(_db, userIds, ct);

            return orders.Select(o =>
            {
                var vm = AdminOrderVmFactory.Create(o, products, _storage);
                vm.User = users.GetValueOrDefault(o.UserId);
                vm.ConfirmedBy = o.ConfirmedById is { } c ? users.GetValueOrDefault(c) : null;
                return vm;
            }).ToList();
        }
    }

    internal class AdminOrderVmFactory : OrderVm
    {
        public static AdminOrderVm Create(Order order, IReadOnlyDictionary<Guid, (string Slug, string? Thumb)> products, IFileStorage storage) =>
            Fill(new AdminOrderVm(), order, products, storage);
    }

    public static class UserRefs
    {
        /// <summary>O'chirilgan foydalanuvchilar ham</summary>
        public static async Task<Dictionary<Guid, UserRefVm>> LoadAsync(IDSDbContext db, IEnumerable<Guid> ids, CancellationToken ct)
        {
            var list = ids.Distinct().ToList();
            return await db.Users.IgnoreQueryFilters().AsNoTracking()
                .Where(u => list.Contains(u.Id))
                .Select(u => new UserRefVm(u.Id, u.PhoneNumber, u.FullName))
                .ToDictionaryAsync(u => u.Id, ct);
        }
    }
}
