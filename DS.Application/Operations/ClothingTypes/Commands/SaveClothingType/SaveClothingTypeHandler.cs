using DS.Application.Common.Exceptions;
using DS.Application.Common.Localization;
using DS.Application.Common.Utilities;
using DS.Application.Interfaces;
using DS.Application.Operations.ClothingTypes.Common;
using DS.Application.Operations.ClothingTypes.Queries.GetAdminClothingTypes;
using DS.Domain.Constants;
using DS.Domain.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DS.Application.Operations.ClothingTypes.Commands.SaveClothingType
{
    public class SaveClothingTypeHandler : IRequestHandler<SaveClothingTypeCommand, AdminClothingTypeVm>
    {
        private readonly IDSDbContext _db;
        private readonly IMediator _mediator;

        public SaveClothingTypeHandler(IDSDbContext db, IMediator mediator)
        {
            _db = db;
            _mediator = mediator;
        }

        public async Task<AdminClothingTypeVm> Handle(SaveClothingTypeCommand request, CancellationToken cancellationToken)
        {
            ClothingType entity;
            if (request.Id is { } id)
            {
                entity = await _db.ClothingTypes.Include(x => x.Translations).FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                    ?? throw new NotFoundException("Kiyim turi", id);
            }
            else
            {
                entity = new ClothingType();
                _db.ClothingTypes.Add(entity);
            }

            var slug = string.IsNullOrWhiteSpace(request.Slug)
                ? Slug.From(TranslationInput.Get(request.Name, LanguageCodes.En) is { Length: > 0 } en ? en : TranslationInput.Get(request.Name, LanguageCodes.Uz))
                : request.Slug.Trim();
            if (string.IsNullOrEmpty(slug))
                throw new BadRequestException("Slug yasab bo'lmadi — uni qo'lda kiriting");
            if (await _db.ClothingTypes.AnyAsync(x => x.Slug == slug && x.Id != entity.Id, cancellationToken))
                throw new ConflictException($"\"{slug}\" slug boshqa kiyim turida bor");

            entity.Slug = slug;
            entity.SortOrder = request.SortOrder;
            entity.IsActive = request.IsActive;

            var languages = await LanguageMap.LoadAsync(_db, cancellationToken);
            languages.Sync(entity.Translations, () => new ClothingTypeTranslate(), (t, code) => t.Name = TranslationInput.Get(request.Name, code));

            await _db.SaveChangesAsync(cancellationToken);
            return (await _mediator.Send(new GetAdminClothingTypesQuery(entity.Id), cancellationToken)).Single();
        }
    }
}
