using DS.Domain.Enums;

namespace DS.Application.Operations.Auth.Commands.Login
{
    public class LoginDto
    {
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public LoginCommand ToCommand(ClientApp app, string? ip, string? userAgent) => new()
        {
            PhoneNumber = PhoneNumber,
            Password = Password,
            App = app,
            Ip = ip,
            UserAgent = userAgent,
        };
    }
}
