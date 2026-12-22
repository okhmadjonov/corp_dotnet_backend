using DS.Application.Operations.Auth.Commands.Register;
using FluentValidation;

namespace DS.Application.Operations.Auth.Commands.ChangePassword
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty().WithMessage("Joriy parolni kiriting");
            RuleFor(x => x.NewPassword).PasswordRules()
                .NotEqual(x => x.CurrentPassword).WithMessage("Yangi parol eskisidan farq qilsin");
        }
    }
}
