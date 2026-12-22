using DS.Application.Common.Exceptions;
using DS.Application.Common.Localization;
using DS.Application.Interfaces;
using DS.Application.Operations.AgeCategories.Common;
using DS.Application.Operations.AgeCategories.Queries.GetAdminAgeCategories;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.AgeCategories.Commands.SaveAgeCategory
{
    public class SaveAgeCategoryHandler : IRequestHandler<SaveAgeCategoryCommand, AdminAgeCategoryVm>
    {
        private readonly IDSDbContext _db;
        private readonly IMediator _mediator;

        public SaveAgeCategoryHandler(IDSDbContext db, IMediator mediator)
        {
            _db = db;
            _mediator = mediator;
        }

        public async Task<AdminAgeCategoryVm> Handle(SaveAgeCategoryCommand request, CancellationToken cancellationToken)
        {
            if (!await _db.Genders.AnyAsync(g => g.Id == request.GenderId, cancellationToken))
                throw new BadRequestException("Bunday jins yo'q");

            AgeCategory entity;
            if (request.Id is { } id)
            {
                entity = await _db.AgeCategories.Include(x => x.Translations).FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                    ?? throw new NotFoundException("Yosh kategoriyasi", id);

                if (entity.GenderId != request.GenderId && await _db.Products.AnyAsync(p => p.AgeCategoryId == id, cancellationToken))
                    throw new ConflictException("Bu kategoriyada lekalolar bor — jinsini o'zgartirib bo'lmaydi");
            }
            else
            {
                entity = new AgeCategory();
                _db.AgeCategories.Add(entity);
            }

            entity.GenderId = request.GenderId;
            entity.MinAgeMonths = request.MinAgeMonths;
            entity.MaxAgeMonths = request.MaxAgeMonths;
            entity.SortOrder = request.SortOrder;
            entity.IsActive = request.IsActive;

            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            languages.Sync(entity.Translations, () => new AgeCategoryTranslate(), (t, code) => t.Name = TranslationInput.Get(request.Name, code));

            await _db.SaveChangesAsync(cancellationToken);
            return (await _mediator.Send(new GetAdminAgeCategoriesQuery(Id: entity.Id), cancellationToken)).Single();
        }
    }
}
