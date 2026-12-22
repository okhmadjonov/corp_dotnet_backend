using FluentValidation;

namespace DS.Application.Operations.Auth.Commands.Login
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Telefon raqamni kiriting");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Parolni kiriting");
        }
    }
}
