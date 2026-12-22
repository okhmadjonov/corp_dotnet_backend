using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using DS.Application.Operations.Catalog.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Cart
{
    public class CartHandlers :
        IRequestHandler<GetCartQuery, CartVm>,
        IRequestHandler<AddToCartCommand, CartVm>,
        IRequestHandler<RemoveFromCartCommand, CartVm>,
        IRequestHandler<ClearCartCommand, CartVm>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentUserService _user;
        private readonly ProductCards _cards;

        public CartHandlers(IDSDbContext db, ICurrentUserService user, ProductCards cards)
        {
            _db = db;
            _user = user;
            _cards = cards;
        }

        /// <summary>Savatchadagi, hozir ham sotib olsa bo'ladigan lekalolar (qo'shilish tartibida)</summary>
        public static IQueryable<Product> Purchasable(IDSDbContext db, ProductCards cards, Guid userId) =>
            cards.Visible()
                .Where(p => p.Price > 0 && !db.Purchases.Any(x => x.UserId == userId && x.ProductId == p.Id))
                .Join(db.CartItems.Where(c => c.UserId == userId), p => p.Id, c => c.ProductId, (p, c) => new { p, c.CreatedAt })
                .OrderBy(x => x.CreatedAt)
                .Select(x => x.p);

        public async Task<CartVm> Handle(GetCartQuery request, CancellationToken cancellationToken)
        {
            var items = await _cards.BuildAsync(Purchasable(_db, _cards, _user.UserId), await _cards.LookupsAsync(cancellationToken), cancellationToken);
            return new CartVm { Items = items };
        }

        public async Task<CartVm> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            var product = await _cards.Visible().Where(p => p.Id == request.ProductId).Select(p => new { p.Price }).FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Lekalo", request.ProductId);
            if (product.Price == 0)
                throw new BadRequestException("Bu lekalo tekin — savatchasiz olish mumkin");
            if (await _db.Purchases.AnyAsync(x => x.UserId == userId && x.ProductId == request.ProductId, cancellationToken))
                throw new ConflictException("Bu lekalo sizda allaqachon bor");

            if (!await _db.CartItems.AnyAsync(c => c.UserId == userId && c.ProductId == request.ProductId, cancellationToken))
            {
                _db.CartItems.Add(new CartItem { UserId = userId, ProductId = request.ProductId, CreatedAt = DateTime.UtcNow });
                try
                {
                    await _db.SaveChangesAsync(cancellationToken);
                }
                catch (DbUpdateException)
                {
                    // parallel qo'shish — allaqachon bor
                }
            }
            return await Handle(new GetCartQuery(), cancellationToken);
        }

        public async Task<CartVm> Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            await _db.CartItems.Where(c => c.UserId == userId && c.ProductId == request.ProductId).ExecuteDeleteAsync(cancellationToken);
            return await Handle(new GetCartQuery(), cancellationToken);
        }

        public async Task<CartVm> Handle(ClearCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            await _db.CartItems.Where(c => c.UserId == userId).ExecuteDeleteAsync(cancellationToken);
            return new CartVm();
        }
    }
}
