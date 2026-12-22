using DS.Application.Common.Utilities;
using DS.Domain.Constants;
using FluentValidation;

namespace DS.Application.Operations.Auth.Commands.Register
{
    public class RegisterValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.PhoneNumber).Must(PhoneNumber.IsValid).WithMessage("Telefon raqam +998 XX XXX XX XX ko'rinishida bo'lsin");
            RuleFor(x => x.Password).PasswordRules();
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ismni kiriting").MaximumLength(150);
            RuleFor(x => x.PreferredLanguage)
                .Must(l => l == null || LanguageCodes.All.Contains(l)).WithMessage("Noma'lum til");
        }
    }

    public static class PasswordRuleExtensions
    {
        /// <summary>Identity sozlamalari bilan bir xil: kamida 8 belgi va bitta raqam</summary>
        public static IRuleBuilderOptions<T, string> PasswordRules<T>(this IRuleBuilder<T, string> rule) =>
            rule.NotEmpty().WithMessage("Parolni kiriting")
                .MinimumLength(8).WithMessage("Parol kamida 8 belgidan iborat bo'lsin")
                .MaximumLength(100)
                .Matches(@"\d").WithMessage("Parolda kamida bitta raqam bo'lsin");
    }
}
