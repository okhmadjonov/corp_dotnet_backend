using DS.Application.Common.Utilities;
using DS.Application.Operations.Auth.Commands.Register;
using DS.Domain.Constants;
using FluentValidation;

namespace DS.Application.Operations.Admin.Users
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.PhoneNumber).Must(p => PhoneNumber.IsValid(PhoneNumber.Normalize(p)))
                .WithMessage("Telefon raqam noto'g'ri (998901234567)");
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ismni kiriting").MaximumLength(150);
            RuleFor(x => x.Password).PasswordRules();
            RuleFor(x => x.Role).Must(r => Roles.All.Contains(r)).WithMessage("Rol: " + string.Join(", ", Roles.All));
        }
    }

    public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Ismni kiriting").MaximumLength(150);
            RuleFor(x => x.Role).Must(r => Roles.All.Contains(r)).WithMessage("Rol: " + string.Join(", ", Roles.All));
        }
    }

    public class ResetUserPasswordValidator : AbstractValidator<ResetUserPasswordCommand>
    {
        public ResetUserPasswordValidator()
        {
            RuleFor(x => x.NewPassword).PasswordRules();
        }
    }
}
