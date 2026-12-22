using DS.Application.Common.Exceptions;
using DS.Application.Common.Models;
using DS.Application.Interfaces;
using DS.Application.Operations.Cart;
using DS.Application.Operations.Catalog.Common;
using DS.Application.Operations.Orders.Common;
using DS.Domain.Enums;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Orders
{
    public class OrderHandlers :
        IRequestHandler<CheckoutCommand, OrderVm>,
        IRequestHandler<GetMyOrdersQuery, PagedResult<OrderVm>>,
        IRequestHandler<GetMyOrderQuery, OrderVm>,
        IRequestHandler<CancelMyOrderCommand, OrderVm>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentUserService _user;
        private readonly ProductCards _cards;
        private readonly IFileStorage _storage;

        public OrderHandlers(IDSDbContext db, ICurrentUserService user, ProductCards cards, IFileStorage storage)
        {
            _db = db;
            _user = user;
            _cards = cards;
            _storage = storage;
        }

        public async Task<OrderVm> Handle(CheckoutCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            var products = await CartHandlers.Purchasable(_db, _cards, userId)
                .Include(p => p.Translations)
                .ToListAsync(cancellationToken);
            if (products.Count == 0)
                throw new BadRequestException("Savatcha bo'sh");

            var lookups = await _cards.LookupsAsync(cancellationToken);
            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Pending,
                TotalAmount = products.Sum(p => p.Price),
            };
            foreach (var p in products)
            {
                var name = lookups.Languages.Pick(p.Translations, lookups.Lang);
                order.Items.Add(new OrderItem { ProductId = p.Id, ProductName = name.Length > 200 ? name[..200] : name, Price = p.Price });
            }
            _db.Orders.Add(order);

            await _db.CartItems.Where(c => c.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return OrderVm.From(order, await OrderProducts.LoadAsync(_db, order.Items.Select(i => i.ProductId), cancellationToken), _storage);
        }

        public async Task<PagedResult<OrderVm>> Handle(GetMyOrdersQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            var query = _db.Orders.AsNoTracking().Where(o => o.UserId == userId);
            var total = await query.CountAsync(cancellationToken);
            var orders = await query.Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt)
                .Skip(request.Skip).Take(request.SafeSize)
                .ToListAsync(cancellationToken);

            var products = await OrderProducts.LoadAsync(_db, orders.SelectMany(o => o.Items).Select(i => i.ProductId), cancellationToken);
            return new PagedResult<OrderVm>(orders.Select(o => OrderVm.From(o, products, _storage)).ToList(), total, request.SafePage, request.SafeSize);
        }

        public async Task<OrderVm> Handle(GetMyOrderQuery request, CancellationToken cancellationToken)
        {
            var order = await LoadAsync(request.Id, tracking: false, cancellationToken);
            return OrderVm.From(order, await OrderProducts.LoadAsync(_db, order.Items.Select(i => i.ProductId), cancellationToken), _storage);
        }

        public async Task<OrderVm> Handle(CancelMyOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await LoadAsync(request.Id, tracking: true, cancellationToken);
            if (order.Status != OrderStatus.Pending)
                throw new ConflictException("Faqat to'lov kutilayotgan buyurtmani bekor qilish mumkin");

            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
            return OrderVm.From(order, await OrderProducts.LoadAsync(_db, order.Items.Select(i => i.ProductId), cancellationToken), _storage);
        }

        /// <summary>Boshqa foydalanuvchining buyurtmasi — 404 (borligini ham bildirmaymiz)</summary>
        private async Task<Order> LoadAsync(Guid id, bool tracking, CancellationToken ct)
        {
            var userId = _user.UserId;
            var query = _db.Orders.Include(o => o.Items).Where(o => o.Id == id && o.UserId == userId);
            if (!tracking) query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Buyurtma", id);
        }
    }
}
