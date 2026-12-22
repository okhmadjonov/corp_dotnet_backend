using DS.Application.Common.Exceptions;
using DS.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.ClothingTypes.Commands.DeleteClothingType
{
    public class DeleteClothingTypeHandler : IRequestHandler<DeleteClothingTypeCommand, Unit>
    {
        private readonly IDSDbContext _db;

        public DeleteClothingTypeHandler(IDSDbContext db) => _db = db;

        public async Task<Unit> Handle(DeleteClothingTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _db.ClothingTypes.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
                ?? throw new NotFoundException("Kiyim turi", request.Id);

            var used = await _db.Products.CountAsync(p => p.ClothingTypeId == request.Id, cancellationToken);
            if (used > 0)
                throw new ConflictException($"Bu turda {used} ta lekalo bor. Avval ularni boshqa turga o'tkazing");

            entity.IsDeleted = true;
            await _db.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
