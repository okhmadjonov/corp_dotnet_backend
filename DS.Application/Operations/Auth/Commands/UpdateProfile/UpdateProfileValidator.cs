using DS.Domain.Constants;
using FluentValidation;

namespace DS.Application.Operations.Auth.Commands.UpdateProfile
{
    public class UpdateProfileValidator : AbstractValidator<UpdateProfileCommand>
    {
        public UpdateProfileValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ismni kiriting").MaximumLength(150);
            RuleFor(x => x.PreferredLanguage)
                .Must(l => l == null || LanguageCodes.All.Contains(l)).WithMessage("Noma'lum til");
        }
    }
}
