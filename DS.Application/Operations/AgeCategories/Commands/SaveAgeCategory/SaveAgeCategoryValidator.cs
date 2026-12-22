using DS.Application.Common.Localization;
using FluentValidation;

namespace DS.Application.Operations.AgeCategories.Commands.SaveAgeCategory
{
    public class SaveAgeCategoryValidator : AbstractValidator<SaveAgeCategoryCommand>
    {
        public SaveAgeCategoryValidator()
        {
            RuleFor(x => x.GenderId).NotEmpty().WithMessage("Jinsni tanlang");
            RuleFor(x => x.Name).TranslatedName(100);
            RuleFor(x => x.MinAgeMonths).InclusiveBetween(0, 1200).When(x => x.MinAgeMonths.HasValue);
            RuleFor(x => x.MaxAgeMonths).InclusiveBetween(1, 1200).When(x => x.MaxAgeMonths.HasValue);
            RuleFor(x => x).Must(x => x.MinAgeMonths < x.MaxAgeMonths)
                .When(x => x.MinAgeMonths.HasValue && x.MaxAgeMonths.HasValue)
                .WithName("maxAgeMonths").WithMessage("\"Gacha\" yoshi \"dan\" yoshidan katta bo'lsin");
        }
    }
}
