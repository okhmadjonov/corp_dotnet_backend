using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.Products.Commands.DeleteProduct
{
    /// <summary>
    /// Soft delete: rasmlar va fayllar diskda qoladi — sotib olganlar o'z lekalolarini yuklab olishda davom etadi.
    /// Savatcha va sevimlilardan olib tashlanadi.
    /// </summary>
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, Unit>
    {
        private readonly IDSDbContext _db;

        public DeleteProductHandler(IDSDbContext db) => _db = db;

        public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _db.Products.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Lekalo", request.Id);

            product.IsDeleted = true;
            product.IsActive = false;
            _db.CartItems.RemoveRange(await _db.CartItems.Where(x => x.ProductId == request.Id).ToListAsync(cancellationToken));
            _db.Favorites.RemoveRange(await _db.Favorites.Where(x => x.ProductId == request.Id).ToListAsync(cancellationToken));

            await _db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
