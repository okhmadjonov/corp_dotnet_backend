using DS.Application.Common.Localization;
using DS.Application.Common.Utilities;
using FluentValidation;

namespace DS.Application.Operations.ClothingTypes.Commands.SaveClothingType
{
    public class SaveClothingTypeValidator : AbstractValidator<SaveClothingTypeCommand>
    {
        public SaveClothingTypeValidator()
        {
            RuleFor(x => x.Name).TranslatedName(100);
            RuleFor(x => x.Slug).Must(Slug.IsValid).MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Slug))
                .WithMessage("Slug faqat lotin kichik harf, raqam va \"-\" dan iborat bo'lsin");
        }
    }
}
