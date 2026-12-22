using DS.Application.Common.Localization;
using DS.Application.Common.Utilities;
using FluentValidation;

namespace DS.Application.Operations.Products.Commands.SaveProduct
{
    public class SaveProductValidator : AbstractValidator<SaveProductCommand>
    {
        public SaveProductValidator()
        {
            RuleFor(x => x.Name).TranslatedName(200);
            RuleFor(x => x.Description).TranslatedText(5000);
            RuleFor(x => x.Slug).Must(Slug.IsValid).MaximumLength(200)
                .When(x => !string.IsNullOrWhiteSpace(x.Slug))
                .WithMessage("Slug faqat lotin kichik harf, raqam va \"-\" dan iborat bo'lsin");
            RuleFor(x => x.Price).InclusiveBetween(0, 100_000_000).WithMessage("Narx 0 dan 100 000 000 so'mgacha")
                .Must(p => decimal.Round(p, 2) == p).WithMessage("Narxda ko'pi bilan 2 xona kasr");
            RuleFor(x => x.SizeRange).MaximumLength(50);
            RuleFor(x => x.AgeCategoryId).NotEmpty().WithMessage("Yosh kategoriyasini tanlang");
            RuleFor(x => x.ClothingTypeId).NotEmpty().WithMessage("Kiyim turini tanlang");
            RuleFor(x => x.SeasonIds).NotEmpty().WithMessage("Kamida bitta faslni tanlang");
        }
    }
}
