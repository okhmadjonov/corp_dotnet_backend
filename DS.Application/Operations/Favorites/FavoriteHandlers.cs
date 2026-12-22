using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using DS.Application.Operations.Catalog.Common;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Favorites
{
    public class FavoriteHandlers :
        IRequestHandler<GetFavoritesQuery, List<ProductCardVm>>,
        IRequestHandler<AddFavoriteCommand, Unit>,
        IRequestHandler<RemoveFavoriteCommand, Unit>
    {
        private readonly IDSDbContext _db;
        private readonly ICurrentUserService _user;
        private readonly ProductCards _cards;

        public FavoriteHandlers(IDSDbContext db, ICurrentUserService user, ProductCards cards)
        {
            _db = db;
            _user = user;
            _cards = cards;
        }

        public async Task<List<ProductCardVm>> Handle(GetFavoritesQuery request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            var query = _cards.Visible()
                .Join(_db.Favorites.Where(f => f.UserId == userId), p => p.Id, f => f.ProductId, (p, f) => new { p, f.CreatedAt })
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => x.p);
            return await _cards.BuildAsync(query, await _cards.LookupsAsync(cancellationToken), cancellationToken);
        }

        public async Task<Unit> Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            if (!await _cards.Visible().AnyAsync(p => p.Id == request.ProductId, cancellationToken))
                throw new NotFoundException("Lekalo", request.ProductId);

            if (!await _db.Favorites.AnyAsync(f => f.UserId == userId && f.ProductId == request.ProductId, cancellationToken))
            {
                _db.Favorites.Add(new Favorite { UserId = userId, ProductId = request.ProductId, CreatedAt = DateTime.UtcNow });
                await SaveIgnoringDuplicateAsync(cancellationToken);
            }
            return Unit.Value;
        }

        public async Task<Unit> Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
        {
            var userId = _user.UserId;
            await _db.Favorites.Where(f => f.UserId == userId && f.ProductId == request.ProductId).ExecuteDeleteAsync(cancellationToken);
            return Unit.Value;
        }

        private async Task SaveIgnoringDuplicateAsync(CancellationToken ct)
        {
            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // parallel ikkinchi bosish — yozuv allaqachon bor
            }
        }
    }
}
