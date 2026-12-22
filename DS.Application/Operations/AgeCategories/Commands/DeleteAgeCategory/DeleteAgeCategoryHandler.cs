using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.AgeCategories.Commands.DeleteAgeCategory
{
    /// <summary>Soft delete. Lekalolar bog'langan bo'lsa — 409.</summary>
    public class DeleteAgeCategoryHandler : IRequestHandler<DeleteAgeCategoryCommand, Unit>
    {
        private readonly IDSDbContext _db;

        public DeleteAgeCategoryHandler(IDSDbContext db) => _db = db;

        public async Task<Unit> Handle(DeleteAgeCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = await _db.AgeCategories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Yosh kategoriyasi", request.Id);

            var used = await _db.Products.CountAsync(p => p.AgeCategoryId == request.Id, cancellationToken);
            if (used > 0)
                throw new ConflictException($"Bu kategoriyada {used} ta lekalo bor. Avval ularni boshqa kategoriyaga o'tkazing");

            entity.IsDeleted = true;
            await _db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
